using Microsoft.EntityFrameworkCore;
using ShopSphereDAL.Models;
using ShopSphereDAL.Repository;

namespace ShopSphereBLL.Service;

public class DeliveryService : IDeliveryService
{
    private static readonly IReadOnlyDictionary<DeliveryStatus, DeliveryStatus[]> AllowedTransitions =
        new Dictionary<DeliveryStatus, DeliveryStatus[]>
        {
            { DeliveryStatus.NotScheduled, new[] { DeliveryStatus.Scheduled, DeliveryStatus.Cancelled } },
            { DeliveryStatus.Scheduled, new[] { DeliveryStatus.PickedUp, DeliveryStatus.Cancelled } },
            { DeliveryStatus.PickedUp, new[] { DeliveryStatus.InTransit, DeliveryStatus.Delivered, DeliveryStatus.Cancelled } },
            { DeliveryStatus.InTransit, new[] { DeliveryStatus.Delivered, DeliveryStatus.Cancelled } }
        };

    private readonly IRepository<Order> _orders;
    private readonly IRepository<Delivery> _deliveries;
    private readonly IUnitOfWork _unitOfWork;

    public DeliveryService(
        IRepository<Order> orders,
        IRepository<Delivery> deliveries,
        IUnitOfWork unitOfWork)
    {
        _orders = orders;
        _deliveries = deliveries;
        _unitOfWork = unitOfWork;
    }

    public async Task<Delivery> ScheduleAsync(
        int orderId,
        DateTime pickupUtc,
        DateTime? expectedDeliveryUtc,
        string? notes,
        CancellationToken cancellationToken = default)
    {
        if (pickupUtc == default)
        {
            throw new ArgumentException("Pickup time is required.", nameof(pickupUtc));
        }

        pickupUtc = NormalizeUtc(pickupUtc);
        if (expectedDeliveryUtc.HasValue)
        {
            expectedDeliveryUtc = NormalizeUtc(expectedDeliveryUtc.Value);
            if (expectedDeliveryUtc <= pickupUtc)
            {
                throw new ArgumentException("Expected delivery time must be later than pickup time.", nameof(expectedDeliveryUtc));
            }
        }

        var order = await _orders.Query()
            .Include(item => item.Delivery)
            .SingleOrDefaultAsync(item => item.Id == orderId, cancellationToken);
        if (order == null)
        {
            throw new KeyNotFoundException("Order was not found.");
        }

        if (order.Status == OrderStatus.Cancelled || order.Status == OrderStatus.Delivered)
        {
            throw new InvalidOperationException("This order cannot be scheduled for delivery.");
        }

        if (order.Delivery != null
            && order.Delivery.Status != DeliveryStatus.NotScheduled
            && order.Delivery.Status != DeliveryStatus.Scheduled)
        {
            throw new InvalidOperationException("A delivery that has started cannot be rescheduled.");
        }

        var delivery = order.Delivery;
        if (delivery == null)
        {
            delivery = new Delivery
            {
                OrderId = order.Id,
                Order = order,
                Status = DeliveryStatus.NotScheduled
            };
            await _deliveries.AddAsync(delivery, cancellationToken);
        }

        delivery.PickupUtc = pickupUtc;
        delivery.ExpectedDeliveryUtc = expectedDeliveryUtc;
        delivery.Notes = NormalizeNotes(notes);
        delivery.Status = DeliveryStatus.Scheduled;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return delivery;
    }

    public async Task<Delivery> UpdateStatusAsync(
        int deliveryId,
        DeliveryStatus status,
        DateTime? deliveredUtc,
        string? notes,
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var delivery = await _deliveries.Query()
                .Include(item => item.Order)
                .SingleOrDefaultAsync(item => item.Id == deliveryId, token);
            if (delivery == null)
            {
                throw new KeyNotFoundException("Delivery was not found.");
            }

            if (delivery.Order.Status == OrderStatus.Cancelled && status != DeliveryStatus.Cancelled)
            {
                throw new InvalidOperationException("A cancelled order cannot continue through delivery.");
            }

            if (!AllowedTransitions.TryGetValue(delivery.Status, out var allowed) || !allowed.Contains(status))
            {
                throw new InvalidOperationException($"Delivery cannot move from {delivery.Status} to {status}.");
            }

            if (status == DeliveryStatus.Delivered)
            {
                if (!deliveredUtc.HasValue)
                {
                    throw new ArgumentException("Actual delivery time is required when marking an order delivered.");
                }

                var actual = NormalizeUtc(deliveredUtc.Value);
                if (!delivery.PickupUtc.HasValue || actual <= delivery.PickupUtc.Value)
                {
                    throw new ArgumentException("Actual delivery time must be later than pickup time.");
                }

                delivery.DeliveredUtc = actual;
                if (delivery.Order.Status == OrderStatus.OutForDelivery || delivery.Order.Status == OrderStatus.ReadyForPickup)
                {
                    delivery.Order.Status = OrderStatus.Delivered;
                }
            }

            delivery.Status = status;
            if (!string.IsNullOrWhiteSpace(notes))
            {
                delivery.Notes = NormalizeNotes(notes);
            }

            await _unitOfWork.SaveChangesAsync(token);
            return delivery;
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Delivery>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _deliveries.Query()
            .AsNoTracking()
            .Include(delivery => delivery.Order)
            .OrderByDescending(delivery => delivery.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Delivery>> GetForCustomerAsync(string customerId, CancellationToken cancellationToken = default)
    {
        return await _deliveries.Query()
            .AsNoTracking()
            .Include(delivery => delivery.Order)
            .Where(delivery => delivery.Order.CustomerId == customerId)
            .OrderByDescending(delivery => delivery.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Delivery?> GetByIdAsync(int deliveryId, CancellationToken cancellationToken = default)
    {
        return _deliveries.Query()
            .AsNoTracking()
            .Include(delivery => delivery.Order)
            .SingleOrDefaultAsync(delivery => delivery.Id == deliveryId, cancellationToken);
    }

    private static DateTime NormalizeUtc(DateTime value)
    {
        if (value.Kind == DateTimeKind.Utc)
        {
            return value;
        }

        if (value.Kind == DateTimeKind.Local)
        {
            return value.ToUniversalTime();
        }

        return DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }

    private static string? NormalizeNotes(string? notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
        {
            return null;
        }

        return notes.Trim();
    }
}
