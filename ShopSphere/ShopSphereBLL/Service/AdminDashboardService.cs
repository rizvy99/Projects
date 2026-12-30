using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopSphereDAL.Models;
using ShopSphereDAL.Repository;

namespace ShopSphereBLL.Service;

public class AdminDashboardService : IAdminDashboardService
{
    private readonly IRepository<IdentityRole> _roles;
    private readonly IRepository<IdentityUserRole<string>> _userRoles;
    private readonly IRepository<Order> _orders;
    private readonly IRepository<Sale> _sales;
    private readonly IRepository<Inventory> _inventory;

    public AdminDashboardService(
        IRepository<IdentityRole> roles,
        IRepository<IdentityUserRole<string>> userRoles,
        IRepository<Order> orders,
        IRepository<Sale> sales,
        IRepository<Inventory> inventory)
    {
        _roles = roles;
        _userRoles = userRoles;
        _orders = orders;
        _sales = sales;
        _inventory = inventory;
    }

    public async Task<AdminDashboardSummary> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var customerRoleId = await _roles.Query()
            .Where(role => role.NormalizedName == "CUSTOMER")
            .Select(role => role.Id)
            .SingleOrDefaultAsync(cancellationToken);

        var customers = 0;
        if (customerRoleId != null)
        {
            customers = await _userRoles.Query()
                .CountAsync(userRole => userRole.RoleId == customerRoleId, cancellationToken);
        }

        var orderCount = await _orders.Query().CountAsync(cancellationToken);
        var salesTotal = await _sales.Query()
            .SumAsync(sale => (decimal?)sale.Amount, cancellationToken) ?? 0m;
        var lowStockProductCount = await _inventory.Query()
            .CountAsync(item => item.AvailableQuantity <= item.ReorderThreshold, cancellationToken);

        return new AdminDashboardSummary(orderCount, salesTotal, customers, lowStockProductCount);
    }
}
