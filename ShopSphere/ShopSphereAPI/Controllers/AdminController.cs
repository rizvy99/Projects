using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereAPI.DTOs;
using ShopSphereBLL.Service;

namespace ShopSphereAPI.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminDashboardService _dashboard;

    public AdminController(IAdminDashboardService dashboard)
    {
        _dashboard = dashboard;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardResponse>> GetDashboard()
    {
        var summary = await _dashboard.GetSummaryAsync();
        return Ok(new DashboardResponse(summary.OrderCount, summary.SalesTotal, summary.CustomerCount, summary.LowStockProductCount));
    }
}



