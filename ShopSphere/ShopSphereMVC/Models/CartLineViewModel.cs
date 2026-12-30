using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class CartLineViewModel
{
    public CartLineViewModel(int productId, string name, string sku, decimal unitPrice, int quantity, decimal lineTotal, string? imageUrl)
    {
        ProductId = productId;
        Name = name;
        Sku = sku;
        UnitPrice = unitPrice;
        Quantity = quantity;
        LineTotal = lineTotal;
        ImageUrl = imageUrl;
    }

    public int ProductId { get; set; }
    public string Name { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
    public string? ImageUrl { get; set; }
}




