namespace ShopSphereBLL.Service;

public class AdminDashboardSummary
{
    public AdminDashboardSummary(int orderCount, decimal salesTotal, int customerCount, int lowStockProductCount)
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



