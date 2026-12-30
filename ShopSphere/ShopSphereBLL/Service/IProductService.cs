using ShopSphereDAL.Models;

namespace ShopSphereBLL.Service;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetActiveProductsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Product> CreateAsync(Product product, int initialStock = 0, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, Product product, CancellationToken cancellationToken = default);
    Task<bool> DeactivateAsync(int id, CancellationToken cancellationToken = default);
}



