using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class InventoryTransactionResponse
{
    public InventoryTransactionResponse(int id, int productId, int quantityChange, string transactionType, string? reason, DateTime createdUtc, int? orderId)
    {
        Id = id;
        ProductId = productId;
        QuantityChange = quantityChange;
        TransactionType = transactionType;
        Reason = reason;
        CreatedUtc = createdUtc;
        OrderId = orderId;
    }

    public int Id { get; set; }
    public int ProductId { get; set; }
    public int QuantityChange { get; set; }
    public string TransactionType { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedUtc { get; set; }
    public int? OrderId { get; set; }
}




