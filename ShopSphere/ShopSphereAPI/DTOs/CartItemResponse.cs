using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class CartItemResponse
{
    public CartItemResponse(int productId, string productName, string sku, decimal unitPrice, int quantity, decimal lineTotal, int availableQuantity)
    {
        ProductId = productId;
        ProductName = productName;
        Sku = sku;
        UnitPrice = unitPrice;
        Quantity = quantity;
        LineTotal = lineTotal;
        AvailableQuantity = availableQuantity;
    }

    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
    public int AvailableQuantity { get; set; }
}




