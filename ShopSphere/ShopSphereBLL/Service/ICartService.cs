using ShopSphereDAL.Models;

namespace ShopSphereBLL.Service;

public interface ICartService
{
    Task<Cart> GetAsync(string customerId, CancellationToken cancellationToken = default);
    Task AddAsync(string customerId, int productId, int quantity, CancellationToken cancellationToken = default);
    Task UpdateQuantityAsync(string customerId, int productId, int quantity, CancellationToken cancellationToken = default);
    Task RemoveAsync(string customerId, int productId, CancellationToken cancellationToken = default);
}



