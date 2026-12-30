using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace ShopSphereDAL.Models;

public class Inventory
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int AvailableQuantity { get; set; }
    public int ReorderThreshold { get; set; } = 5;
    public DateTime LastUpdatedUtc { get; set; } = DateTime.UtcNow;
}




