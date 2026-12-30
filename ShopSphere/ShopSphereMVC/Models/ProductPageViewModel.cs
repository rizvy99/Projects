using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class ProductPageViewModel
{
    public IReadOnlyList<ApiProduct> Products { get; set; } = new List<ApiProduct>();
    public IReadOnlyList<ApiCategory> Categories { get; set; } = new List<ApiCategory>();
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public int TotalItems { get; set; }
}




