using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class ApiInventoryTransaction
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int QuantityChange { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public DateTime CreatedUtc { get; set; }
    public int? OrderId { get; set; }
}




