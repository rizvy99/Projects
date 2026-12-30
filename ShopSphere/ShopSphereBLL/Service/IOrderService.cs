using ShopSphereDAL.Models;

namespace ShopSphereBLL.Service;

public interface IOrderService
{
    Task<Order> PlaceOrderAsync(string customerId, string shippingAddress, string? contactPhone,
        IReadOnlyCollection<OrderLineRequest> lines, decimal deliveryFee = 0, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(int orderId, OrderStatus nextStatus, CancellationToken cancellationToken = default);
    Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetForCustomerAsync(string customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default);
}



