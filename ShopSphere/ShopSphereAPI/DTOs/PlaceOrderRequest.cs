using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class PlaceOrderRequest
{
    [Required]
    [StringLength(250, MinimumLength = 5)]
    public string ShippingAddress { get; set; } = string.Empty;
    [Phone]
    [StringLength(30)]
    public string? ContactPhone { get; set; }
    [Required]
    [MinLength(1)]
    public List<OrderLineRequestDto> Items { get; set; } = new List<OrderLineRequestDto>();
}




