using Microsoft.EntityFrameworkCore;
using ShopSphereDAL.Models;
using ShopSphereDAL.Repository;

namespace ShopSphereBLL.Service;

public class PaymentService : IPaymentService
{
    private readonly IRepository<Payment> _payments;
    private readonly IRepository<Order> _orders;
    private readonly IRepository<Sale> _sales;
    private readonly IUnitOfWork _unitOfWork;

    public PaymentService(
        IRepository<Payment> payments,
        IRepository<Order> orders,
        IRepository<Sale> sales,
        IUnitOfWork unitOfWork)
    {
        _payments = payments;
        _orders = orders;
        _sales = sales;
        _unitOfWork = unitOfWork;
    }

    public Task<Payment?> GetLatestForOrderAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return _payments.Query()
            .AsNoTracking()
            .Where(payment => payment.OrderId == orderId)
            .OrderByDescending(payment => payment.CreatedUtc)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Payment>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _payments.Query()
            .AsNoTracking()
            .OrderByDescending(payment => payment.CreatedUtc)
            .Take(500)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateStatusAsync(int paymentId, PaymentStatus status, CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var payment = await _payments.Query()
                .Include(item => item.Order)
                .SingleOrDefaultAsync(item => item.Id == paymentId, token);
            if (payment == null)
            {
                throw new KeyNotFoundException("Payment was not found.");
            }

            bool valid;
            if (payment.Status == PaymentStatus.Pending)
            {
                valid = status == PaymentStatus.Successful || status == PaymentStatus.Failed;
            }
            else if (payment.Status == PaymentStatus.Successful)
            {
                valid = status == PaymentStatus.Refunded;
            }
            else
            {
                valid = false;
            }

            if (!valid)
            {
                throw new InvalidOperationException($"Payment cannot move from {payment.Status} to {status}.");
            }

            if (status == PaymentStatus.Successful)
            {
                if (payment.Order.Status == OrderStatus.Cancelled)
                {
                    throw new InvalidOperationException("A cancelled order cannot be marked as paid.");
                }

                if (payment.Amount != payment.Order.Total)
                {
                    throw new InvalidOperationException("Payment amount does not match the order total.");
                }

                if (payment.Order.Status == OrderStatus.Pending)
                {
                    payment.Order.Status = OrderStatus.Confirmed;
                }

                var existingSale = await _sales.Query()
                    .AnyAsync(sale => sale.OrderId == payment.OrderId, token);
                if (!existingSale)
                {
                    await _sales.AddAsync(new Sale { OrderId = payment.OrderId, Amount = payment.Amount }, token);
                }
            }

            payment.Status = status;
            payment.UpdatedUtc = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(token);
        }, cancellationToken);
    }

    public async Task<Payment> ProcessDemoAsync(int orderId, DemoPaymentRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request), "Payment amount cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(request.Method) || request.Method.Length > 40)
        {
            throw new ArgumentException("A valid payment method is required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var order = await _orders.Query().SingleOrDefaultAsync(item => item.Id == orderId, token);
            if (order == null)
            {
                throw new KeyNotFoundException("Order was not found.");
            }

            if (order.Status == OrderStatus.Cancelled)
            {
                throw new InvalidOperationException("A cancelled order cannot be paid.");
            }

            if (request.Amount != order.Total)
            {
                throw new InvalidOperationException("Payment amount does not match the order total.");
            }

            var existingSuccess = await _payments.Query()
                .Where(payment => payment.OrderId == orderId && payment.Status == PaymentStatus.Successful)
                .OrderByDescending(payment => payment.CreatedUtc)
                .FirstOrDefaultAsync(token);
            if (existingSuccess != null)
            {
                return existingSuccess;
            }

            var payment = new Payment
            {
                OrderId = orderId,
                Amount = order.Total,
                Method = request.Method.Trim(),
                TransactionReference = $"DEMO-{Guid.NewGuid():N}".Substring(0, 21)
            };

            if (request.Method.Equals("CashOnDelivery", StringComparison.OrdinalIgnoreCase))
            {
                payment.Status = PaymentStatus.Pending;
            }
            else if (request.SimulateSuccess)
            {
                payment.Status = PaymentStatus.Successful;
            }
            else
            {
                payment.Status = PaymentStatus.Failed;
            }

            await _payments.AddAsync(payment, token);
            if (payment.Status == PaymentStatus.Successful)
            {
                if (order.Status == OrderStatus.Pending)
                {
                    order.Status = OrderStatus.Confirmed;
                }

                var existingSale = await _sales.Query()
                    .AnyAsync(sale => sale.OrderId == orderId, token);
                if (!existingSale)
                {
                    await _sales.AddAsync(new Sale { OrderId = orderId, Amount = order.Total }, token);
                }
            }

            await _unitOfWork.SaveChangesAsync(token);
            return payment;
        }, cancellationToken);
    }
}
