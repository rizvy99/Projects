using ShopSphereDAL.Models;

namespace ShopSphereBLL.Service;

public interface IInventoryService
{
    Task<IReadOnlyList<Inventory>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Inventory?> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InventoryTransaction>> GetTransactionsAsync(int? productId = null, CancellationToken cancellationToken = default);
    Task AdjustStockAsync(int productId, int quantityChange, string reason, CancellationToken cancellationToken = default);
}



