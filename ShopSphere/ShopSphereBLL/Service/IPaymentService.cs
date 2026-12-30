using ShopSphereDAL.Models;

namespace ShopSphereBLL.Service;

public interface IPaymentService
{
    Task<Payment> ProcessDemoAsync(int orderId, DemoPaymentRequest request, CancellationToken cancellationToken = default);
    Task<Payment?> GetLatestForOrderAsync(int orderId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Payment>> GetAllAsync(CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(int paymentId, PaymentStatus status, CancellationToken cancellationToken = default);
}



