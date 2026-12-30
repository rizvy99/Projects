using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereMVC.Models;
using ShopSphereMVC.Services;

namespace ShopSphereMVC.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ShopSphereApiClient _api;
    private readonly ILogger<AdminController> _logger;

    public AdminController(ShopSphereApiClient api, ILogger<AdminController> logger)
    {
        _api = api;
        _logger = logger;
    }
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var summary = await _api.GetAsync<ApiDashboard>("api/admin/dashboard", cancellationToken) ?? new ApiDashboard();
            var orders = await _api.GetAsync<IReadOnlyList<ApiOrder>>("api/orders", cancellationToken) ?? Array.Empty<ApiOrder>();
            var inventory = await _api.GetAsync<IReadOnlyList<ApiInventory>>("api/inventory", cancellationToken) ?? Array.Empty<ApiInventory>();
            var products = await _api.GetAsync<ApiPagedResponse<ApiProduct>>("api/products?pageSize=100", cancellationToken);
            var productMap = products?.Items.ToDictionary(p => p.Id) ?? new();
            var lowStock = inventory.Where(i => i.AvailableQuantity <= i.ReorderThreshold)
                .Select(i => (i, productMap.GetValueOrDefault(i.ProductId)?.Name ?? $"Product {i.ProductId}", productMap.GetValueOrDefault(i.ProductId)?.Sku ?? ""))
                .ToArray();
            return View(new AdminDashboardViewModel { Summary = summary, RecentOrders = orders.Take(8).ToArray(), LowStock = lowStock });
        }
        catch (ShopSphereApiException ex) when (ex.StatusCode == 401)
        {
            _logger.LogWarning(ex, "Admin dashboard request used an expired API session.");
            TempData["Error"] = "Your sign-in session expired. Please sign in again.";
            return RedirectToAction("Login", "Account", new { returnUrl = "/Admin" });
        }
        catch (ShopSphereApiException ex)
        {
            _logger.LogWarning(ex, "Admin dashboard API request failed.");
            TempData["Error"] = $"ShopSphere API returned {ex.StatusCode}: {ex.Message}";
            return View(new AdminDashboardViewModel());
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Admin dashboard could not connect to the API.");
            TempData["Error"] = "Could not connect to ShopSphereAPI at http://localhost:5242. Check that the API is running.";
            return View(new AdminDashboardViewModel());
        }
    }

    public async Task<IActionResult> Products(CancellationToken cancellationToken)
    {
        var products = await _api.GetAsync<ApiPagedResponse<ApiProduct>>("api/products?pageSize=100", cancellationToken);
        var categories = await _api.GetAsync<IReadOnlyList<ApiCategory>>("api/categories", cancellationToken);
        return View(new AdminProductsViewModel { Products = products?.Items ?? Array.Empty<ApiProduct>(), Categories = categories ?? Array.Empty<ApiCategory>() });
    }

    [HttpGet]
    public async Task<IActionResult> CreateProduct(CancellationToken cancellationToken) =>
        View("ProductForm", new AdminProductFormViewModel { Categories = await _api.GetAsync<IReadOnlyList<ApiCategory>>("api/categories", cancellationToken) ?? Array.Empty<ApiCategory>() });

    [HttpGet]
    public async Task<IActionResult> EditProduct(int id, CancellationToken cancellationToken)
    {
        var product = await _api.GetAsync<ApiProduct>($"api/products/{id}", cancellationToken);
        if (product == null) return NotFound();
        return View("ProductForm", new AdminProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Sku = product.Sku,
            Price = product.Price,
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId,
            Categories = await _api.GetAsync<IReadOnlyList<ApiCategory>>("api/categories", cancellationToken) ?? Array.Empty<ApiCategory>()
        });
    }

    [HttpPost]
    public async Task<IActionResult> SaveProduct(AdminProductFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await _api.GetAsync<IReadOnlyList<ApiCategory>>("api/categories", cancellationToken) ?? Array.Empty<ApiCategory>();
            return View("ProductForm", model);
        }
        try
        {
            var request = new { model.Name, model.Description, model.Sku, model.Price, model.ImageUrl, model.CategoryId, model.InitialStock };
            if (model.Id.HasValue)
                await _api.PutAsync($"api/products/{model.Id.Value}", request, cancellationToken);
            else
                await _api.PostAsync<ApiProduct>("api/products", request, cancellationToken);
            TempData["Notice"] = model.Id.HasValue ? "Product updated." : "Product created.";
            return RedirectToAction(nameof(Products));
        }
        catch (ShopSphereApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Categories = await _api.GetAsync<IReadOnlyList<ApiCategory>>("api/categories", cancellationToken) ?? Array.Empty<ApiCategory>();
            return View("ProductForm", model);
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeactivateProduct(int id, CancellationToken cancellationToken)
    {
        await _api.DeleteAsync($"api/products/{id}", cancellationToken);
        TempData["Notice"] = "Product deactivated.";
        return RedirectToAction(nameof(Products));
    }

    public async Task<IActionResult> Categories(CancellationToken cancellationToken) =>
        View(await _api.GetAsync<IReadOnlyList<ApiCategory>>("api/categories", cancellationToken) ?? Array.Empty<ApiCategory>());

    [HttpPost]
    public async Task<IActionResult> SaveCategory(AdminCategoryFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(Categories));
        try
        {
            var request = new { model.Name, model.Description };
            if (model.Id.HasValue) await _api.PutAsync($"api/categories/{model.Id.Value}", request, cancellationToken);
            else await _api.PostAsync<ApiCategory>("api/categories", request, cancellationToken);
            TempData["Notice"] = "Category saved.";
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    public async Task<IActionResult> DeactivateCategory(int id, CancellationToken cancellationToken)
    {
        await _api.DeleteAsync($"api/categories/{id}", cancellationToken);
        TempData["Notice"] = "Category deactivated.";
        return RedirectToAction(nameof(Categories));
    }

    public async Task<IActionResult> Inventory(CancellationToken cancellationToken)
    {
        var inventory = await _api.GetAsync<IReadOnlyList<ApiInventory>>("api/inventory", cancellationToken) ?? Array.Empty<ApiInventory>();
        var products = await _api.GetAsync<ApiPagedResponse<ApiProduct>>("api/products?pageSize=100", cancellationToken);
        var transactions = await _api.GetAsync<IReadOnlyList<ApiInventoryTransaction>>("api/inventory/transactions", cancellationToken) ?? Array.Empty<ApiInventoryTransaction>();
        return View(new AdminInventoryViewModel { Inventory = inventory, Products = products?.Items ?? Array.Empty<ApiProduct>(), Transactions = transactions });
    }

    [HttpPost]
    public async Task<IActionResult> AdjustStock(int productId, int quantityChange, string reason, CancellationToken cancellationToken)
    {
        try
        {
            await _api.PostAsync($"api/inventory/{productId}/adjustments", new { QuantityChange = quantityChange, Reason = reason }, cancellationToken);
            TempData["Notice"] = "Stock adjustment saved.";
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Inventory));
    }

    public async Task<IActionResult> Orders(CancellationToken cancellationToken) =>
        View(await _api.GetAsync<IReadOnlyList<ApiOrder>>("api/orders", cancellationToken) ?? Array.Empty<ApiOrder>());

    [HttpPost]
    public async Task<IActionResult> UpdateOrderStatus(int id, string status, CancellationToken cancellationToken)
    {
        if (!new[] { "Pending", "Confirmed", "Processing", "ReadyForPickup", "OutForDelivery", "Delivered", "Cancelled" }.Contains(status, StringComparer.Ordinal))
            return BadRequest();
        try
        {
            await _api.PutAsync($"api/orders/{id}/status", new { Status = status }, cancellationToken);
            TempData["Notice"] = "Order status updated.";
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Orders));
    }

    public async Task<IActionResult> Deliveries(CancellationToken cancellationToken)
    {
        var deliveries = await _api.GetAsync<IReadOnlyList<ApiDelivery>>("api/deliveries", cancellationToken) ?? Array.Empty<ApiDelivery>();
        var orders = await _api.GetAsync<IReadOnlyList<ApiOrder>>("api/orders", cancellationToken) ?? Array.Empty<ApiOrder>();
        return View(new AdminDeliveriesViewModel { Deliveries = deliveries, Orders = orders });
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
        return RedirectToAction(nameof(Deliveries));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateDelivery(int id, string status, DateTime? deliveredUtc, string? notes, CancellationToken cancellationToken)
    {
        if (!new[] { "NotScheduled", "Scheduled", "PickedUp", "InTransit", "Delivered", "Cancelled" }.Contains(status, StringComparer.Ordinal)) return BadRequest();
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
        return RedirectToAction(nameof(Deliveries));
    }

    public async Task<IActionResult> Sales(DateTime? from, DateTime? to, CancellationToken cancellationToken)
    {
        var query = new List<string>();
        if (from.HasValue) query.Add($"fromUtc={Uri.EscapeDataString(ToUtc(from.Value.Date).ToString("O"))}");
        if (to.HasValue) query.Add($"toUtc={Uri.EscapeDataString(ToUtc(to.Value.Date.AddDays(1)).ToString("O"))}");
        var path = "api/sales" + (query.Count == 0 ? "" : "?" + string.Join("&", query));
        var payments = await _api.GetAsync<IReadOnlyList<ApiPayment>>("api/payments", cancellationToken) ?? Array.Empty<ApiPayment>();
        return View(new AdminSalesViewModel { Sales = await _api.GetAsync<IReadOnlyList<ApiSale>>(path, cancellationToken) ?? Array.Empty<ApiSale>(), Payments = payments, From = from, To = to });
    }

    public async Task<IActionResult> Users(CancellationToken cancellationToken) =>
        View(await _api.GetAsync<IReadOnlyList<ApiUser>>("api/users", cancellationToken) ?? Array.Empty<ApiUser>());

    [HttpPost]
    public async Task<IActionResult> CreateStaff(string email, string displayName, string password, CancellationToken cancellationToken)
    {
        try
        {
            await _api.PostAsync<ApiUser>("api/users/staff", new { Email = email, DisplayName = displayName, Password = password }, cancellationToken);
            TempData["Notice"] = "Staff account created.";
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    public async Task<IActionResult> SetUserActive(string id, bool isActive, CancellationToken cancellationToken)
    {
        try
        {
            await _api.PutAsync($"api/users/{Uri.EscapeDataString(id)}/active", new { IsActive = isActive }, cancellationToken);
            TempData["Notice"] = "Account status updated.";
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    public async Task<IActionResult> UpdatePaymentStatus(int id, string status, CancellationToken cancellationToken)
    {
        if (!new[] { "Successful", "Failed", "Refunded" }.Contains(status, StringComparer.Ordinal)) return BadRequest();
        try
        {
            await _api.PutAsync($"api/payments/{id}/status", new { Status = status }, cancellationToken);
            TempData["Notice"] = "Payment status updated.";
        }
        catch (ShopSphereApiException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Sales));
    }

    private static DateTime ToUtc(DateTime value) => value.Kind == DateTimeKind.Utc
        ? value
        : DateTime.SpecifyKind(value, DateTimeKind.Local).ToUniversalTime();
}






