using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class ApiCart
{
    public int Id { get; set; }
    public IReadOnlyList<ApiCartItem> Items { get; set; } = Array.Empty<ApiCartItem>();
    public decimal Subtotal { get; set; }
}




