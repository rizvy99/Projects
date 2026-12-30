using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class CheckoutViewModel
{
    [Required]
    [StringLength(250, MinimumLength = 5)]
    [Display(Name = "Delivery address")]
    public string ShippingAddress { get; set; } = string.Empty;
    [Required]
    [Phone]
    [StringLength(30)]
    public string ContactPhone { get; set; } = string.Empty;
    [Required]
    public string PaymentMethod { get; set; } = "DemoOnline";
    [Display(Name = "Simulate successful payment")]
    public bool SimulateSuccess { get; set; } = true;
}




