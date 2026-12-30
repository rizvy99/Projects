using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class DeliveryResponse
{
    public DeliveryResponse(int id, int orderId, string customerId, DateTime? pickupUtc, DateTime? expectedDeliveryUtc,
        DateTime? deliveredUtc, DeliveryStatus status, string? notes)
    {
        Id = id;
        OrderId = orderId;
        CustomerId = customerId;
        PickupUtc = pickupUtc;
        ExpectedDeliveryUtc = expectedDeliveryUtc;
        DeliveredUtc = deliveredUtc;
        Status = status;
        Notes = notes;
    }

    public int Id { get; set; }
    public int OrderId { get; set; }
    public string CustomerId { get; set; }
    public DateTime? PickupUtc { get; set; }
    public DateTime? ExpectedDeliveryUtc { get; set; }
    public DateTime? DeliveredUtc { get; set; }
    public DeliveryStatus Status { get; set; }
    public string? Notes { get; set; }
}




