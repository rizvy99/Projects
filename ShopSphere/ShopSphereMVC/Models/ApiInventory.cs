using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class ApiInventory
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int AvailableQuantity { get; set; }
    public int ReorderThreshold { get; set; }
    public DateTime LastUpdatedUtc { get; set; }
}




