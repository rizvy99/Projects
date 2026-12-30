using ShopSphereDAL.Models;

namespace ShopSphereBLL.Service;

public interface ISalesService
{
    Task<IReadOnlyList<Sale>> GetAsync(DateTime? fromUtc = null, DateTime? toUtc = null, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalAsync(DateTime? fromUtc = null, DateTime? toUtc = null, CancellationToken cancellationToken = default);
}



