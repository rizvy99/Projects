using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class PaymentResponse
{
    public PaymentResponse(int id, int orderId, decimal amount, string method, string? transactionReference, PaymentStatus status, DateTime createdUtc)
    {
        Id = id;
        OrderId = orderId;
        Amount = amount;
        Method = method;
        TransactionReference = transactionReference;
        Status = status;
        CreatedUtc = createdUtc;
    }

    public int Id { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; }
    public string? TransactionReference { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime CreatedUtc { get; set; }
}




