using ShopSphereDAL.Models;
using ShopSphereDAL.Repository;

namespace ShopSphereBLL.Service;

public class InventoryService : IInventoryService
{
    private readonly IRepository<Inventory> _inventory;
    private readonly IRepository<InventoryTransaction> _transactions;

    public InventoryService(
        IRepository<Inventory> inventory,
        IRepository<InventoryTransaction> transactions)
    {
        _inventory = inventory;
        _transactions = transactions;
    }

    public Task<IReadOnlyList<Inventory>> GetAllAsync(CancellationToken cancellationToken = default) => _inventory.GetAllAsync(cancellationToken);
    public async Task<Inventory?> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default) =>
        (await _inventory.FindAsync(i => i.ProductId == productId, cancellationToken)).SingleOrDefault();

    public async Task<IReadOnlyList<InventoryTransaction>> GetTransactionsAsync(int? productId = null, CancellationToken cancellationToken = default)
    {
        var rows = productId.HasValue
            ? await _transactions.FindAsync(t => t.ProductId == productId.Value, cancellationToken)
            : await _transactions.GetAllAsync(cancellationToken);
        return rows.OrderByDescending(t => t.CreatedUtc).Take(200).ToArray();
    }

    public async Task AdjustStockAsync(int productId, int quantityChange, string reason, CancellationToken cancellationToken = default)
    {
        if (quantityChange == 0) throw new ArgumentOutOfRangeException(nameof(quantityChange), "Stock adjustment cannot be zero.");
        var record = (await _inventory.FindAsync(i => i.ProductId == productId, cancellationToken)).SingleOrDefault()
            ?? throw new KeyNotFoundException("Inventory record was not found.");
        var nextQuantity = checked(record.AvailableQuantity + quantityChange);
        if (nextQuantity < 0) throw new InvalidOperationException("Stock cannot become negative.");
        record.AvailableQuantity = nextQuantity;
        record.LastUpdatedUtc = DateTime.UtcNow;
        _inventory.Update(record);
        await _transactions.AddAsync(new InventoryTransaction
        {
            ProductId = productId,
            QuantityChange = quantityChange,
            TransactionType = quantityChange > 0 ? "StockAdded" : "StockRemoved",
            Reason = string.IsNullOrWhiteSpace(reason) ? "Manual adjustment" : reason.Trim()
        }, cancellationToken);
        await _inventory.SaveChangesAsync(cancellationToken);
    }
}



