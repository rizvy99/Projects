using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class HomePageViewModel
{
    public IReadOnlyList<ApiCategory> Categories { get; set; } = new List<ApiCategory>();
    public IReadOnlyList<ApiProduct> Products { get; set; } = new List<ApiProduct>();
}




