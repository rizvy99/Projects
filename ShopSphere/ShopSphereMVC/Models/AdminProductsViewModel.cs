using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class AdminProductsViewModel
{
    public IReadOnlyList<ApiProduct> Products { get; set; } = new List<ApiProduct>();
    public IReadOnlyList<ApiCategory> Categories { get; set; } = new List<ApiCategory>();
}




