using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class AdminDashboardViewModel
{
    public ApiDashboard Summary { get; set; } = new ApiDashboard();
    public IReadOnlyList<ApiOrder> RecentOrders { get; set; } = new List<ApiOrder>();
    public IReadOnlyList<(ApiInventory Inventory, string ProductName, string Sku)> LowStock { get; set; } = new List<(ApiInventory Inventory, string ProductName, string Sku)>();
}




