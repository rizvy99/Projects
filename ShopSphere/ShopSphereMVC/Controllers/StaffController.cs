using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereMVC.Models;
using ShopSphereMVC.Services;

namespace ShopSphereMVC.Controllers;

[Authorize(Roles = "Staff")]
public class StaffController : Controller
{
    private readonly ShopSphereApiClient _api;
    private readonly ILogger<StaffController> _logger;

    public StaffController(ShopSphereApiClient api, ILogger<StaffController> logger)
    {
        _api = api;
        _logger = logger;
    }
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var orders = await _api.GetAsync<IReadOnlyList<ApiOrder>>("api/orders", cancellationToken) ?? Array.Empty<ApiOrder>();
            var inventory = await _api.GetAsync<IReadOnlyList<ApiInventory>>("api/inventory", cancellationToken) ?? Array.Empty<ApiInventory>();
            var deliveries = await _api.GetAsync<IReadOnlyList<ApiDelivery>>("api/deliveries", cancellationToken) ?? Array.Empty<ApiDelivery>();
            var products = await _api.GetAsync<ApiPagedResponse<ApiProduct>>("api/products?pageSize=100", cancellationToken);
            return View(new StaffDashboardViewModel
            {
                Orders = orders,
                Deliveries = deliveries,
                Inventory = inventory,
                Products = products?.Items.ToDictionary(p => p.Id) ?? new Dictionary<int, ApiProduct>()
            });
        }
        catch (ShopSphereApiException ex) when (ex.StatusCode == 401)
        {
            _logger.LogWarning(ex, "Staff dashboard request used an expired API session.");
            TempData["Error"] = "Your sign-in session expired. Please sign in again.";
            return RedirectToAction("Login", "Account", new { returnUrl = "/Staff" });
        }
        catch (ShopSphereApiException ex)
        {
            _logger.LogWarning(ex, "Unable to load staff dashboard.");
            TempData["Error"] = $"ShopSphere API returned {ex.StatusCode}: {ex.Message}";
            return View(new StaffDashboardViewModel());
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Staff dashboard could not connect to the API.");
            TempData["Error"] = "Could not connect to ShopSphereAPI at http://localhost:5242. Check that the API is running.";
            return View(new StaffDashboardViewModel());
        }
    }

    [HttpPost]
    public async Task<IActionResult> UpdateOrderStatus(int id, string status, CancellationToken cancellationToken)
    {
        var allowedNames = new[] { "Pending", "Confirmed", "Processing", "ReadyForPickup", "OutForDelivery", "Delivered", "Cancelled" };
        if (!allowedNames.Contains(status, StringComparer.Ordinal)) return BadRequest();
        try
        {
            await _api.PutAsync($"api/orders/{id}/status", new { Status = status }, cancellationToken);
            TempData["Notice"] = "Order status updated.";
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ScheduleDelivery(int orderId, DateTime pickupUtc, DateTime? expectedDeliveryUtc, string? notes, CancellationToken cancellationToken)
    {
        try
        {
            await _api.PutAsync<ApiDelivery>($"api/deliveries/orders/{orderId}/schedule", new
            {
                PickupUtc = ToUtc(pickupUtc),
                ExpectedDeliveryUtc = expectedDeliveryUtc.HasValue ? (DateTime?)ToUtc(expectedDeliveryUtc.Value) : null,
                Notes = notes
            }, cancellationToken);
            TempData["Notice"] = "Delivery scheduled.";
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateDelivery(int id, string status, DateTime? deliveredUtc, string? notes, CancellationToken cancellationToken)
    {
        var allowedNames = new[] { "Scheduled", "PickedUp", "InTransit", "Delivered", "Cancelled" };
        if (!allowedNames.Contains(status, StringComparer.Ordinal)) return BadRequest();
        try
        {
            await _api.PutAsync<ApiDelivery>($"api/deliveries/{id}/status", new
            {
                Status = status,
                DeliveredUtc = deliveredUtc.HasValue ? (DateTime?)ToUtc(deliveredUtc.Value) : null,
                Notes = notes
            }, cancellationToken);
            TempData["Notice"] = "Delivery status updated.";
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    private static DateTime ToUtc(DateTime value) => value.Kind == DateTimeKind.Utc
        ? value
        : DateTime.SpecifyKind(value, DateTimeKind.Local).ToUniversalTime();
}





