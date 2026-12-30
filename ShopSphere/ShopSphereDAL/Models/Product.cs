using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace ShopSphereDAL.Models;

public class Product
{
    public int Id { get; set; }
    [Required]
    [StringLength(160)]
    public string Name { get; set; } = string.Empty;
    [StringLength(2000)]
    public string? Description { get; set; }
    [Required]
    [StringLength(40)]
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    [StringLength(500)]
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public Inventory? Inventory { get; set; }
}




