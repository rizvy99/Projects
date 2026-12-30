using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class OrderLineRequestDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }
    [Range(1, 1000)]
    public int Quantity { get; set; }
}




