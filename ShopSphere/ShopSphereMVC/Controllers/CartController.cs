using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ShopSphereMVC.Models;
using ShopSphereMVC.Services;

namespace ShopSphereMVC.Controllers;

public class CartController : Controller
{
    private readonly ShopSphereApiClient _api;
    private readonly ILogger<CartController> _logger;

    public CartController(ShopSphereApiClient api, ILogger<CartController> logger)
    {
        _api = api;
        _logger = logger;
    }
    private const string GuestCartKey = "GuestCart";

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            if (IsCustomer())
            {
                var cart = await _api.GetAsync<ApiCart>("api/cart", cancellationToken);
                HttpContext.Session.SetInt32("CartCount", cart?.Items.Sum(i => i.Quantity) ?? 0);
                return View(new CartPageViewModel
                {
                    Items = cart?.Items.Select(i => new CartLineViewModel(i.ProductId, i.ProductName, i.Sku, i.UnitPrice, i.Quantity, i.LineTotal, null)).ToArray() ?? Array.Empty<CartLineViewModel>(),
                    IsGuestCart = false
                });
            }
            var guestPage = await GetGuestCartPageAsync(cancellationToken);
            HttpContext.Session.SetInt32("CartCount", guestPage.Items.Sum(i => i.Quantity));
            return View(guestPage);
        }
        catch (Exception ex) when (ex is ShopSphereApiException or HttpRequestException)
        {
            _logger.LogWarning(ex, "Unable to load cart.");
            TempData["Error"] = "The cart service is unavailable. Try again shortly.";
            return View(new CartPageViewModel());
        }
    }

    [HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1, CancellationToken cancellationToken = default)
    {
        if (productId <= 0 || quantity is < 1 or > 99) return BadRequest();
        try
        {
            if (IsCustomer()) await _api.PostAsync("api/cart/items", new { ProductId = productId, Quantity = quantity }, cancellationToken);
            else
            {
                var product = await _api.GetAsync<ApiProduct>($"api/products/{productId}", cancellationToken);
                if (product == null) return NotFound();
                var lines = ReadGuestCart();
                var line = lines.SingleOrDefault(x => x.ProductId == productId);
                var newQuantity = (line?.Quantity ?? 0) + quantity;
                if (newQuantity > 99) newQuantity = 99;
                if (line == null) lines.Add(new GuestCartLine { ProductId = productId, Quantity = newQuantity });
                else line.Quantity = newQuantity;
                SaveGuestCart(lines);
            }
            TempData["Notice"] = "Added to your cart.";
            if (IsCustomer())
            {
                var cart = await _api.GetAsync<ApiCart>("api/cart", cancellationToken);
                HttpContext.Session.SetInt32("CartCount", cart?.Items.Sum(i => i.Quantity) ?? 0);
            }
            else HttpContext.Session.SetInt32("CartCount", ReadGuestCart().Sum(i => i.Quantity));
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Unable to add product to cart.");
            TempData["Error"] = "The cart service is unavailable. Try again shortly.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Update(int productId, int quantity, CancellationToken cancellationToken)
    {
        if (productId <= 0 || quantity is < 1 or > 99) return BadRequest();
        try
        {
            if (IsCustomer()) await _api.PutAsync($"api/cart/items/{productId}", new { Quantity = quantity }, cancellationToken);
            else
            {
                var lines = ReadGuestCart();
                var line = lines.SingleOrDefault(x => x.ProductId == productId);
                if (line != null) line.Quantity = quantity;
                SaveGuestCart(lines);
            }
            if (IsCustomer())
            {
                var cart = await _api.GetAsync<ApiCart>("api/cart", cancellationToken);
                HttpContext.Session.SetInt32("CartCount", cart?.Items.Sum(i => i.Quantity) ?? 0);
            }
            else HttpContext.Session.SetInt32("CartCount", ReadGuestCart().Sum(i => i.Quantity));
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int productId, CancellationToken cancellationToken)
    {
        if (IsCustomer()) await _api.DeleteAsync($"api/cart/items/{productId}", cancellationToken);
        else SaveGuestCart(ReadGuestCart().Where(x => x.ProductId != productId).ToList());
        if (IsCustomer())
        {
            var cart = await _api.GetAsync<ApiCart>("api/cart", cancellationToken);
            HttpContext.Session.SetInt32("CartCount", cart?.Items.Sum(i => i.Quantity) ?? 0);
        }
        else HttpContext.Session.SetInt32("CartCount", ReadGuestCart().Sum(i => i.Quantity));
        return RedirectToAction(nameof(Index));
    }

    private bool IsCustomer() => User.Identity?.IsAuthenticated == true && User.IsInRole("Customer");

    private List<GuestCartLine> ReadGuestCart()
    {
        var json = HttpContext.Session.GetString(GuestCartKey);
        if (string.IsNullOrWhiteSpace(json)) return new();
        try { return JsonSerializer.Deserialize<List<GuestCartLine>>(json) ?? new(); }
        catch (JsonException) { return new(); }
    }

    private void SaveGuestCart(List<GuestCartLine> lines) =>
        HttpContext.Session.SetString(GuestCartKey, JsonSerializer.Serialize(lines.Where(x => x.ProductId > 0 && x.Quantity > 0)));

    private async Task<CartPageViewModel> GetGuestCartPageAsync(CancellationToken cancellationToken)
    {
        var products = await _api.GetAsync<ApiPagedResponse<ApiProduct>>("api/products?pageSize=100", cancellationToken);
        var byId = products?.Items.ToDictionary(p => p.Id) ?? new();
        var lines = ReadGuestCart().Where(line => byId.ContainsKey(line.ProductId)).Select(line =>
        {
            var product = byId[line.ProductId];
            return new CartLineViewModel(product.Id, product.Name, product.Sku, product.Price, line.Quantity, product.Price * line.Quantity, product.ImageUrl);
        }).ToArray();
        return new CartPageViewModel { Items = lines, IsGuestCart = true };
    }
}






