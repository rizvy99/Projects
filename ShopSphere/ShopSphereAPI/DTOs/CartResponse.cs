using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class CartResponse
{
    public CartResponse(int id, IReadOnlyList<CartItemResponse> items, decimal subtotal)
    {
        Id = id;
        Items = items;
        Subtotal = subtotal;
    }

    public int Id { get; set; }
    public IReadOnlyList<CartItemResponse> Items { get; set; }
    public decimal Subtotal { get; set; }
}




