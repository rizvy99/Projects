using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereMVC.Models;
using ShopSphereMVC.Services;

namespace ShopSphereMVC.Controllers;

public class AccountController : Controller
{
    private readonly ShopSphereApiClient _api;
    private readonly ILogger<AccountController> _logger;

    public AccountController(ShopSphereApiClient api, ILogger<AccountController> logger)
    {
        _api = api;
        _logger = logger;
    }
    private const string GuestCartKey = "GuestCart";

    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            var auth = await _api.PostAsync<ApiAuthResponse>("api/auth/login", new { model.Email, model.Password }, cancellationToken);
            if (auth == null) throw new ShopSphereApiException(500, "The API did not return an authentication response.");
            await EstablishSessionAsync(auth);
            if (auth.Roles.Contains("Customer", StringComparer.OrdinalIgnoreCase))
            {
                await MergeGuestCartAsync(cancellationToken);
            }
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl)) return LocalRedirect(model.ReturnUrl);
            return RedirectToAction("Index", auth.Roles.Contains("Admin") ? "Admin" : auth.Roles.Contains("Staff") ? "Staff" : "Home");
        }
        catch (ShopSphereApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "ShopSphere API login request failed.");
            ModelState.AddModelError(string.Empty, "The account service is unavailable. Try again shortly.");
            return View(model);
        }
    }

    [AllowAnonymous]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            var auth = await _api.PostAsync<ApiAuthResponse>("api/auth/register", new { model.DisplayName, model.Email, model.Password }, cancellationToken);
            if (auth == null) throw new ShopSphereApiException(500, "The API did not return an authentication response.");
            await EstablishSessionAsync(auth);
            await MergeGuestCartAsync(cancellationToken);
            return RedirectToAction("Index", "Home");
        }
        catch (ShopSphereApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "ShopSphere API registration request failed.");
            ModelState.AddModelError(string.Empty, "The account service is unavailable. Try again shortly.");
            return View(model);
        }
    }

    [Authorize]
    public IActionResult Profile() => View();

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Remove("ApiAccessToken");
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    private async Task EstablishSessionAsync(ApiAuthResponse auth)
    {
        HttpContext.Session.SetString("ApiAccessToken", auth.AccessToken);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, auth.UserId),
            new(ClaimTypes.Name, auth.DisplayName ?? auth.Email),
            new(ClaimTypes.Email, auth.Email),
            new("display_name", auth.DisplayName ?? string.Empty)
        };
        claims.AddRange(auth.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties { IsPersistent = false, AllowRefresh = true, ExpiresUtc = auth.ExpiresUtc });
    }

    private async Task MergeGuestCartAsync(CancellationToken cancellationToken)
    {
        var json = HttpContext.Session.GetString(GuestCartKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            var existingCart = await _api.GetAsync<ApiCart>("api/cart", cancellationToken);
            HttpContext.Session.SetInt32("CartCount", existingCart?.Items.Sum(i => i.Quantity) ?? 0);
            return;
        }
        try
        {
            var lines = JsonSerializer.Deserialize<List<GuestCartLine>>(json) ?? new();
            foreach (var line in lines)
                await _api.PostAsync("api/cart/items", new { line.ProductId, line.Quantity }, cancellationToken);
            HttpContext.Session.Remove(GuestCartKey);
            var cart = await _api.GetAsync<ApiCart>("api/cart", cancellationToken);
            HttpContext.Session.SetInt32("CartCount", cart?.Items.Sum(i => i.Quantity) ?? 0);
        }
        catch (Exception ex) when (ex is ShopSphereApiException or HttpRequestException or JsonException)
        {
            _logger.LogInformation(ex, "Guest cart could not be merged into the customer cart.");
            TempData["Notice"] = "You are signed in, but one or more guest-cart items could not be added. Review your cart before checkout.";
        }
    }
}





