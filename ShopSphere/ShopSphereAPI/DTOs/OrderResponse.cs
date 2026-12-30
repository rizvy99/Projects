using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class OrderResponse
{
    public OrderResponse(int id, string customerId, DateTime createdUtc, OrderStatus status, string shippingAddress,
        string? contactPhone, decimal subtotal, decimal deliveryFee, decimal total, IReadOnlyList<OrderItemResponse> items)
    {
        Id = id;
        CustomerId = customerId;
        CreatedUtc = createdUtc;
        Status = status;
        ShippingAddress = shippingAddress;
        ContactPhone = contactPhone;
        Subtotal = subtotal;
        DeliveryFee = deliveryFee;
        Total = total;
        Items = items;
    }

    public int Id { get; set; }
    public string CustomerId { get; set; }
    public DateTime CreatedUtc { get; set; }
    public OrderStatus Status { get; set; }
    public string ShippingAddress { get; set; }
    public string? ContactPhone { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Total { get; set; }
    public IReadOnlyList<OrderItemResponse> Items { get; set; }
}




