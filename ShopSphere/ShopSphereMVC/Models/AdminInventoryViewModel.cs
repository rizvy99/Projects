using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class AdminInventoryViewModel
{
    public IReadOnlyList<ApiInventory> Inventory { get; set; } = new List<ApiInventory>();
    public IReadOnlyList<ApiProduct> Products { get; set; } = new List<ApiProduct>();
    public IReadOnlyList<ApiInventoryTransaction> Transactions { get; set; } = new List<ApiInventoryTransaction>();
}




