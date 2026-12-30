using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class ScheduleDeliveryRequest
{
    [Required]
    public DateTime? PickupUtc { get; set; }
    public DateTime? ExpectedDeliveryUtc { get; set; }
    [StringLength(500)]
    public string? Notes { get; set; }
}




