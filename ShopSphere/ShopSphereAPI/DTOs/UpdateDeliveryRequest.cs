using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class UpdateDeliveryRequest
{
    [EnumDataType(typeof(DeliveryStatus))]
    public DeliveryStatus Status { get; set; }
    public DateTime? DeliveredUtc { get; set; }
    [StringLength(500)]
    public string? Notes { get; set; }
}




