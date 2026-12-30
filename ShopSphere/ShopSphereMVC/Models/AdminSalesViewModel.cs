using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class AdminSalesViewModel
{
    public IReadOnlyList<ApiSale> Sales { get; set; } = new List<ApiSale>();
    public IReadOnlyList<ApiPayment> Payments { get; set; } = new List<ApiPayment>();
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public decimal Total => Sales.Sum(s => s.Amount);
}




