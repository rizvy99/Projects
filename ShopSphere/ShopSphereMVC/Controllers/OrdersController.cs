using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereMVC.Models;
using ShopSphereMVC.Services;

namespace ShopSphereMVC.Controllers;

[Authorize(Roles = "Customer")]
public class OrdersController : Controller
{
    private readonly ShopSphereApiClient _api;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(ShopSphereApiClient api, ILogger<OrdersController> logger)
    {
        _api = api;
        _logger = logger;
    }
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try { return View(await _api.GetAsync<IReadOnlyList<ApiOrder>>("api/orders/mine", cancellationToken) ?? Array.Empty<ApiOrder>()); }
        catch (ShopSphereApiException ex)
        {
            _logger.LogWarning(ex, "Unable to load customer orders.");
            TempData["Error"] = "Your order history is unavailable right now.";
            return View(Array.Empty<ApiOrder>());
        }
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var order = await _api.GetAsync<ApiOrder>($"api/orders/{id}", cancellationToken);
        if (order == null) return NotFound();
        try { ViewBag.Payment = await _api.GetAsync<ApiPayment>($"api/payments/orders/{id}", cancellationToken); }
        catch (ShopSphereApiException ex) when (ex.StatusCode == 404) { ViewBag.Payment = null; }
        var deliveries = await _api.GetAsync<IReadOnlyList<ApiDelivery>>("api/deliveries/mine", cancellationToken) ?? Array.Empty<ApiDelivery>();
        ViewBag.Delivery = deliveries.FirstOrDefault(d => d.OrderId == id);
        return View(order);
    }

    [HttpPost]
    public async Task<IActionResult> RetryPayment(int id, bool simulateSuccess, CancellationToken cancellationToken)
    {
        var order = await _api.GetAsync<ApiOrder>($"api/orders/{id}", cancellationToken);
        if (order == null) return NotFound();
        try
        {
            var payment = await _api.PostAsync<ApiPayment>($"api/payments/orders/{id}", new
            {
                Amount = order.Total,
                Method = "DemoOnline",
                SimulateSuccess = simulateSuccess
            }, cancellationToken);
            TempData[payment?.Status == "Successful" ? "Notice" : "Error"] = payment?.Status == "Successful"
                ? "Demo payment succeeded."
                : "Demo payment failed. Try again when ready.";
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }
}





