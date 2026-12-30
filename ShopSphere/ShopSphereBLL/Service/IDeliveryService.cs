using ShopSphereDAL.Models;

namespace ShopSphereBLL.Service;

public interface IDeliveryService
{
    Task<Delivery> ScheduleAsync(int orderId, DateTime pickupUtc, DateTime? expectedDeliveryUtc, string? notes, CancellationToken cancellationToken = default);
    Task<Delivery> UpdateStatusAsync(int deliveryId, DeliveryStatus status, DateTime? deliveredUtc, string? notes, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Delivery>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Delivery>> GetForCustomerAsync(string customerId, CancellationToken cancellationToken = default);
    Task<Delivery?> GetByIdAsync(int deliveryId, CancellationToken cancellationToken = default);
}



