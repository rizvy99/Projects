using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class DashboardResponse
{
    public DashboardResponse(int orderCount, decimal salesTotal, int customerCount, int lowStockProductCount)
    {
        OrderCount = orderCount;
        SalesTotal = salesTotal;
        CustomerCount = customerCount;
        LowStockProductCount = lowStockProductCount;
    }

    public int OrderCount { get; set; }
    public decimal SalesTotal { get; set; }
    public int CustomerCount { get; set; }
    public int LowStockProductCount { get; set; }
}




