using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class StaffDashboardViewModel
{
    public IReadOnlyList<ApiOrder> Orders { get; set; } = new List<ApiOrder>();
    public IReadOnlyList<ApiDelivery> Deliveries { get; set; } = new List<ApiDelivery>();
    public IReadOnlyList<ApiInventory> Inventory { get; set; } = new List<ApiInventory>();
    public IReadOnlyDictionary<int, ApiProduct> Products { get; set; } = new Dictionary<int, ApiProduct>();
}




