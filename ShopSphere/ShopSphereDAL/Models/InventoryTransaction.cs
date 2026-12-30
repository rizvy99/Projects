using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace ShopSphereDAL.Models;

public class InventoryTransaction
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int QuantityChange { get; set; }
    [Required]
    [StringLength(40)]
    public string TransactionType { get; set; } = string.Empty;
    [StringLength(300)]
    public string? Reason { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public int? OrderId { get; set; }
    public Order? Order { get; set; }
}




