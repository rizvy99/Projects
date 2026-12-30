using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class DemoPaymentRequestDto
{
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal Amount { get; set; }
    [Required]
    [RegularExpression("^(DemoOnline|CashOnDelivery)$")]
    public string Method { get; set; } = "DemoOnline";
    public bool SimulateSuccess { get; set; }
}




