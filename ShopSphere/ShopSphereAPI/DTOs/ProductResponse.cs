using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class ProductResponse
{
    public ProductResponse(int id, string name, string? description, string sku, decimal price, string? imageUrl, int categoryId, bool isActive)
    {
        Id = id;
        Name = name;
        Description = description;
        Sku = sku;
        Price = price;
        ImageUrl = imageUrl;
        CategoryId = categoryId;
        IsActive = isActive;
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string Sku { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public bool IsActive { get; set; }
}




