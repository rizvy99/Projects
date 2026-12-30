using ShopSphereAPI.DTOs;
using ShopSphereDAL.Models;

namespace ShopSphereAPI.Mappings;

public static class ApiMapper
{
    public static ProductResponse ToResponse(Product item) => new(item.Id, item.Name, item.Description, item.Sku, item.Price, item.ImageUrl, item.CategoryId, item.IsActive);
    public static CategoryResponse ToResponse(Category item) => new(item.Id, item.Name, item.Description, item.IsActive);
    public static InventoryResponse ToResponse(Inventory item) => new(item.Id, item.ProductId, item.AvailableQuantity, item.ReorderThreshold, item.LastUpdatedUtc);
    public static InventoryTransactionResponse ToResponse(InventoryTransaction item) => new(item.Id, item.ProductId, item.QuantityChange, item.TransactionType, item.Reason, item.CreatedUtc, item.OrderId);
    public static PaymentResponse ToResponse(Payment item) => new(item.Id, item.OrderId, item.Amount, item.Method, item.TransactionReference, item.Status, item.CreatedUtc);
    public static DeliveryResponse ToResponse(Delivery item) => new(item.Id, item.OrderId, item.Order.CustomerId, item.PickupUtc, item.ExpectedDeliveryUtc, item.DeliveredUtc, item.Status, item.Notes);
    public static SaleResponse ToResponse(Sale item) => new(item.Id, item.OrderId, item.Amount, item.SaleUtc);
    public static OrderResponse ToResponse(Order item) => new(item.Id, item.CustomerId, item.CreatedUtc, item.Status, item.ShippingAddress,
        item.ContactPhone, item.Subtotal, item.DeliveryFee, item.Total,
        item.Items.Select(i => new OrderItemResponse(i.ProductId, i.Product.Name, i.Quantity, i.UnitPrice, i.LineTotal)).ToArray());
    public static CartResponse ToResponse(Cart item) => new(item.Id,
        item.Items.Select(i => new CartItemResponse(i.ProductId, i.Product.Name, i.Product.Sku, i.Product.Price, i.Quantity,
            i.Product.Price * i.Quantity, i.Product.Inventory?.AvailableQuantity ?? 0)).ToArray(),
        item.Items.Sum(i => i.Product.Price * i.Quantity));
}



