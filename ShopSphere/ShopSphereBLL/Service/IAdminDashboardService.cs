namespace ShopSphereBLL.Service;

public interface IAdminDashboardService
{
    Task<AdminDashboardSummary> GetSummaryAsync(CancellationToken cancellationToken = default);
}



