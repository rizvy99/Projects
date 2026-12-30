using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class ApiOrder
{
    public int Id { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; }
    public string Status { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string? ContactPhone { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Total { get; set; }
    public IReadOnlyList<ApiOrderItem> Items { get; set; } = Array.Empty<ApiOrderItem>();
}




