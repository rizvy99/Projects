using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace ShopSphereDAL.Models;

public class Cart
{
    public int Id { get; set; }
    [Required]
    public string CustomerId { get; set; } = string.Empty;
    public ApplicationUser Customer { get; set; } = null!;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}




