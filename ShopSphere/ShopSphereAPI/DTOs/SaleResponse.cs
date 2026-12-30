using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class SaleResponse
{
    public SaleResponse(int id, int orderId, decimal amount, DateTime saleUtc)
    {
        Id = id;
        OrderId = orderId;
        Amount = amount;
        SaleUtc = saleUtc;
    }

    public int Id { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public DateTime SaleUtc { get; set; }
}




