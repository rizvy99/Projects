using Microsoft.EntityFrameworkCore;
using ShopSphereDAL.Models;
using ShopSphereDAL.Repository;

namespace ShopSphereBLL.Service;

public class OrderService : IOrderService
{
    private static readonly IReadOnlyDictionary<OrderStatus, OrderStatus[]> AllowedTransitions =
        new Dictionary<OrderStatus, OrderStatus[]>
        {
            { OrderStatus.Pending, new[] { OrderStatus.Confirmed, OrderStatus.Cancelled } },
            { OrderStatus.Confirmed, new[] { OrderStatus.Processing, OrderStatus.Cancelled } },
            { OrderStatus.Processing, new[] { OrderStatus.ReadyForPickup, OrderStatus.OutForDelivery, OrderStatus.Cancelled } },
            { OrderStatus.ReadyForPickup, new[] { OrderStatus.Delivered, OrderStatus.Cancelled } },
            { OrderStatus.OutForDelivery, new[] { OrderStatus.Delivered, OrderStatus.Cancelled } }
        };

    private readonly IRepository<Order> _orders;
    private readonly IRepository<OrderItem> _orderItems;
    private readonly IRepository<Product> _products;
    private readonly IRepository<Inventory> _inventory;
    private readonly IRepository<InventoryTransaction> _inventoryTransactions;
    private readonly IRepository<Delivery> _deliveries;
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(
        IRepository<Order> orders,
        IRepository<OrderItem> orderItems,
        IRepository<Product> products,
        IRepository<Inventory> inventory,
        IRepository<InventoryTransaction> inventoryTransactions,
        IRepository<Delivery> deliveries,
        IUnitOfWork unitOfWork)
    {
        _orders = orders;
        _orderItems = orderItems;
        _products = products;
        _inventory = inventory;
        _inventoryTransactions = inventoryTransactions;
        _deliveries = deliveries;
        _unitOfWork = unitOfWork;
    }

    public async Task<Order> PlaceOrderAsync(
        string customerId,
        string shippingAddress,
        string? contactPhone,
        IReadOnlyCollection<OrderLineRequest> lines,
        decimal deliveryFee = 0,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(shippingAddress);

        if (lines == null || lines.Count == 0)
        {
            throw new ArgumentException("An order must contain at least one item.", nameof(lines));
        }

        if (deliveryFee < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(deliveryFee));
        }

        if (lines.Any(line => line.ProductId <= 0 || line.Quantity <= 0))
        {
            throw new ArgumentException("Every order line must have a valid product and positive quantity.", nameof(lines));
        }

        if (lines.GroupBy(line => line.ProductId).Any(group => group.Count() > 1))
        {
            throw new ArgumentException("Each product can appear only once in the order lines.", nameof(lines));
        }

        return await _unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var order = new Order
            {
                CustomerId = customerId,
                ShippingAddress = shippingAddress.Trim(),
                ContactPhone = string.IsNullOrWhiteSpace(contactPhone) ? null : contactPhone.Trim(),
                DeliveryFee = deliveryFee
            };

            foreach (var line in lines)
            {
                var product = await _products.Query()
                    .Include(item => item.Inventory)
                    .SingleOrDefaultAsync(item => item.Id == line.ProductId && item.IsActive, token);
                if (product == null)
                {
                    throw new KeyNotFoundException($"Active product {line.ProductId} was not found.");
                }

                if (product.Inventory == null || product.Inventory.AvailableQuantity < line.Quantity)
                {
                    throw new InvalidOperationException($"There is not enough stock for {product.Name}.");
                }

                product.Inventory.AvailableQuantity -= line.Quantity;
                product.Inventory.LastUpdatedUtc = DateTime.UtcNow;
                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Product = product,
                    Quantity = line.Quantity,
                    UnitPrice = product.Price,
                    LineTotal = product.Price * line.Quantity
                });

                await _inventoryTransactions.AddAsync(new InventoryTransaction
                {
                    ProductId = product.Id,
                    QuantityChange = -line.Quantity,
                    TransactionType = "OrderPlaced",
                    Reason = "Stock reserved for order",
                    Order = order
                }, token);

                order.Subtotal += product.Price * line.Quantity;
            }

            order.Total = order.Subtotal + order.DeliveryFee;
            await _orders.AddAsync(order, token);
            await _unitOfWork.SaveChangesAsync(token);
            return order;
        }, cancellationToken);
    }

    public async Task UpdateStatusAsync(int orderId, OrderStatus nextStatus, CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var order = await _orders.Query().SingleOrDefaultAsync(item => item.Id == orderId, token);
            if (order == null)
            {
                throw new KeyNotFoundException("Order was not found.");
            }

            if (!AllowedTransitions.TryGetValue(order.Status, out var allowed) || !allowed.Contains(nextStatus))
            {
                throw new InvalidOperationException($"Order cannot move from {order.Status} to {nextStatus}.");
            }

            if (nextStatus == OrderStatus.Cancelled)
            {
                await ReleaseReservedStockAsync(order, token);
            }

            order.Status = nextStatus;
            await _unitOfWork.SaveChangesAsync(token);
        }, cancellationToken);
    }

    private async Task ReleaseReservedStockAsync(Order order, CancellationToken cancellationToken)
    {
        var delivery = await _deliveries.Query()
            .SingleOrDefaultAsync(item => item.OrderId == order.Id, cancellationToken);
        if (delivery != null && delivery.Status == DeliveryStatus.Delivered)
        {
            throw new InvalidOperationException("An order with a completed delivery cannot be cancelled.");
        }

        if (delivery != null)
        {
            delivery.Status = DeliveryStatus.Cancelled;
        }

        var orderItems = await _orderItems.Query()
            .Where(item => item.OrderId == order.Id)
            .Select(item => new { item.ProductId, item.Quantity })
            .ToListAsync(cancellationToken);

        foreach (var orderItem in orderItems)
        {
            var inventory = await _inventory.Query()
                .SingleAsync(item => item.ProductId == orderItem.ProductId, cancellationToken);
            inventory.AvailableQuantity = checked(inventory.AvailableQuantity + orderItem.Quantity);
            inventory.LastUpdatedUtc = DateTime.UtcNow;

            await _inventoryTransactions.AddAsync(new InventoryTransaction
            {
                ProductId = orderItem.ProductId,
                OrderId = order.Id,
                QuantityChange = orderItem.Quantity,
                TransactionType = "OrderCancelled",
                Reason = "Reserved stock released"
            }, cancellationToken);
        }
    }

    public Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return _orders.Query()
            .AsNoTracking()
            .Include(order => order.Items)
            .ThenInclude(item => item.Product)
            .SingleOrDefaultAsync(order => order.Id == orderId, cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetForCustomerAsync(string customerId, CancellationToken cancellationToken = default)
    {
        return await _orders.Query()
            .AsNoTracking()
            .Where(order => order.CustomerId == customerId)
            .Include(order => order.Items)
            .ThenInclude(item => item.Product)
            .OrderByDescending(order => order.CreatedUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _orders.Query()
            .AsNoTracking()
            .Include(order => order.Items)
            .ThenInclude(item => item.Product)
            .OrderByDescending(order => order.CreatedUtc)
            .ToListAsync(cancellationToken);
    }
}
