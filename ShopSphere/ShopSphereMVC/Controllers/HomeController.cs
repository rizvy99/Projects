using Microsoft.AspNetCore.Mvc;
using ShopSphereMVC.Models;
using ShopSphereMVC.Services;

namespace ShopSphereMVC.Controllers;

public class HomeController : Controller
{
    private readonly ShopSphereApiClient _api;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ShopSphereApiClient api, ILogger<HomeController> logger)
    {
        _api = api;
        _logger = logger;
    }
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var categories = await _api.GetAsync<IReadOnlyList<ApiCategory>>("api/categories", cancellationToken) ?? Array.Empty<ApiCategory>();
            var products = await _api.GetAsync<ApiPagedResponse<ApiProduct>>("api/products?pageSize=8", cancellationToken);
            return View(new HomePageViewModel { Categories = categories, Products = products?.Items ?? Array.Empty<ApiProduct>() });
        }
        catch (ShopSphereApiException ex)
        {
            _logger.LogWarning(ex, "API request failed while loading storefront home.");
            ViewBag.ApiMessage = ex.StatusCode >= 500
                ? "The product API could not read the catalog. Check that SQL Server is running and the ShopSphere database migration has been applied."
                : "The product API returned an error while loading the catalog. Check the API logs for details.";
            return View(new HomePageViewModel());
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Could not connect to ShopSphere API.");
            ViewBag.ApiMessage = "Could not connect to the ShopSphere API. Start the API and check its configured address.";
            return View(new HomePageViewModel());
        }
    }

    public IActionResult Error() => View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
}






