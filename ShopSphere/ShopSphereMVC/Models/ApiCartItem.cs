using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class ApiCartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
    public int AvailableQuantity { get; set; }
}




