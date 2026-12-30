using Microsoft.AspNetCore.Mvc;
using ShopSphereMVC.Models;
using ShopSphereMVC.Services;

namespace ShopSphereMVC.Controllers;

public class ProductsController : Controller
{
    private readonly ShopSphereApiClient _api;

    public ProductsController(ShopSphereApiClient api)
    {
        _api = api;
    }
    public async Task<IActionResult> Index(string? search, int? categoryId, int page = 1, CancellationToken cancellationToken = default)
    {
        var path = $"api/products?search={Uri.EscapeDataString(search ?? string.Empty)}&categoryId={categoryId}&page={Math.Max(1, page)}&pageSize=12";
        var products = await _api.GetAsync<ApiPagedResponse<ApiProduct>>(path, cancellationToken);
        var categories = await _api.GetAsync<IReadOnlyList<ApiCategory>>("api/categories", cancellationToken);
        return View(new ProductPageViewModel
        {
            Products = products?.Items ?? Array.Empty<ApiProduct>(),
            Categories = categories ?? Array.Empty<ApiCategory>(),
            Search = search,
            CategoryId = categoryId,
            Page = products?.Page ?? 1,
            PageSize = products?.PageSize ?? 12,
            TotalItems = products?.TotalItems ?? 0
        });
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var product = await _api.GetAsync<ApiProduct>($"api/products/{id}", cancellationToken);
        if (product == null) return NotFound();
        var categories = await _api.GetAsync<IReadOnlyList<ApiCategory>>("api/categories", cancellationToken) ?? Array.Empty<ApiCategory>();
        ViewBag.CategoryName = categories.FirstOrDefault(c => c.Id == product.CategoryId)?.Name ?? "ShopSphere";
        return View(product);
    }
}






