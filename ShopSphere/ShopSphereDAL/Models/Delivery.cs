using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace ShopSphereDAL.Models;

public class Delivery
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public DateTime? PickupUtc { get; set; }
    public DateTime? ExpectedDeliveryUtc { get; set; }
    public DateTime? DeliveredUtc { get; set; }
    public DeliveryStatus Status { get; set; } = DeliveryStatus.NotScheduled;
    [StringLength(500)]
    public string? Notes { get; set; }
}




