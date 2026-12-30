using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereMVC.Models;
using ShopSphereMVC.Services;

namespace ShopSphereMVC.Controllers;

[Authorize(Roles = "Customer")]
public class CheckoutController : Controller
{
    private readonly ShopSphereApiClient _api;
    private readonly ILogger<CheckoutController> _logger;

    public CheckoutController(ShopSphereApiClient api, ILogger<CheckoutController> logger)
    {
        _api = api;
        _logger = logger;
    }
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var cart = await _api.GetAsync<ApiCart>("api/cart", cancellationToken);
        if (cart == null || cart.Items.Count == 0)
        {
            TempData["Notice"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }
        ViewBag.Cart = cart;
        return View(new CheckoutViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Place(CheckoutViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return await ReturnCheckoutWithCartAsync(model, cancellationToken);
        if (model.PaymentMethod != "DemoOnline" && model.PaymentMethod != "CashOnDelivery")
        {
            ModelState.AddModelError(nameof(model.PaymentMethod), "Choose a supported demo payment method.");
            return await ReturnCheckoutWithCartAsync(model, cancellationToken);
        }
        ApiOrder? placedOrder = null;
        try
        {
            var cart = await _api.GetAsync<ApiCart>("api/cart", cancellationToken);
            if (cart == null || cart.Items.Count == 0) return RedirectToAction("Index", "Cart");
            var order = await _api.PostAsync<ApiOrder>("api/orders", new
            {
                model.ShippingAddress,
                model.ContactPhone,
                Items = cart.Items.Select(i => new { i.ProductId, i.Quantity }).ToArray()
            }, cancellationToken);
            if (order == null) throw new ShopSphereApiException(500, "The API did not return the created order.");
            placedOrder = order;
            foreach (var line in cart.Items) await _api.DeleteAsync($"api/cart/items/{line.ProductId}", cancellationToken);
            var payment = await _api.PostAsync<ApiPayment>($"api/payments/orders/{order.Id}", new
            {
                Amount = order.Total,
                Method = model.PaymentMethod,
                SimulateSuccess = model.SimulateSuccess
            }, cancellationToken);
            TempData["Notice"] = payment?.Status == "Successful"
                ? "Your demo payment succeeded and your order is confirmed."
                : payment?.Status == "Pending"
                    ? "Your order is placed. Cash on Delivery is pending until fulfillment."
                    : "Your order is saved, but the demo payment failed. You can retry from order details.";
            return RedirectToAction("Details", "Orders", new { id = order.Id });
        }
        catch (ShopSphereApiException ex)
        {
            _logger.LogInformation(ex, "Checkout was rejected by the API.");
            if (placedOrder != null)
            {
                TempData["Error"] = "The order was saved, but the remaining checkout steps did not finish. Review the order and payment status.";
                return RedirectToAction("Details", "Orders", new { id = placedOrder.Id });
            }
            ModelState.AddModelError(string.Empty, ex.Message);
            return await ReturnCheckoutWithCartAsync(model, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Checkout could not reach the API.");
            if (placedOrder != null)
            {
                TempData["Error"] = "The order was saved, but payment could not be confirmed. Review the order status.";
                return RedirectToAction("Details", "Orders", new { id = placedOrder.Id });
            }
            ModelState.AddModelError(string.Empty, "Checkout is unavailable. Try again shortly.");
            return await ReturnCheckoutWithCartAsync(model, cancellationToken);
        }
    }

    private async Task<IActionResult> ReturnCheckoutWithCartAsync(CheckoutViewModel model, CancellationToken cancellationToken)
    {
        ViewBag.Cart = await _api.GetAsync<ApiCart>("api/cart", cancellationToken);
        return View("Index", model);
    }
}





