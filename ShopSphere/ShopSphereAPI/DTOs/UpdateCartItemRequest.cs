using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class UpdateCartItemRequest
{
    [Range(1, 1000)]
    public int Quantity { get; set; }
}




