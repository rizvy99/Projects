using Microsoft.EntityFrameworkCore;
using ShopSphereDAL.Models;
using ShopSphereDAL.Repository;

namespace ShopSphereBLL.Service;

public class SalesService : ISalesService
{
    private readonly IRepository<Sale> _sales;

    public SalesService(IRepository<Sale> sales)
    {
        _sales = sales;
    }

    private IQueryable<Sale> Filter(DateTime? fromUtc, DateTime? toUtc)
    {
        var sales = _sales.Query().AsNoTracking();

        if (fromUtc.HasValue)
        {
            sales = sales.Where(sale => sale.SaleUtc >= fromUtc.Value);
        }

        if (toUtc.HasValue)
        {
            sales = sales.Where(sale => sale.SaleUtc < toUtc.Value);
        }

        return sales;
    }

    public async Task<IReadOnlyList<Sale>> GetAsync(
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        CancellationToken cancellationToken = default)
    {
        return await Filter(fromUtc, toUtc)
            .OrderByDescending(sale => sale.SaleUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalAsync(
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        CancellationToken cancellationToken = default)
    {
        return await Filter(fromUtc, toUtc)
            .SumAsync(sale => (decimal?)sale.Amount, cancellationToken) ?? 0m;
    }
}
