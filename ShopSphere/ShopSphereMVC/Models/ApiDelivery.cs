using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class ApiDelivery
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public DateTime? PickupUtc { get; set; }
    public DateTime? ExpectedDeliveryUtc { get; set; }
    public DateTime? DeliveredUtc { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
}




