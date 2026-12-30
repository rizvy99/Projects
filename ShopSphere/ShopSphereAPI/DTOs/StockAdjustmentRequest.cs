using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class StockAdjustmentRequest
{
    [Range(-1000000, 1000000)]
    public int QuantityChange { get; set; }
    [Required]
    [StringLength(300)]
    public string Reason { get; set; } = string.Empty;
}




