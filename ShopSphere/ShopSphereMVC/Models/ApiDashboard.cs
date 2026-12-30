using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class ApiDashboard
{
    public int OrderCount { get; set; }
    public decimal SalesTotal { get; set; }
    public int CustomerCount { get; set; }
    public int LowStockProductCount { get; set; }
}




