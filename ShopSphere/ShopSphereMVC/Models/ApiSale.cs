using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class ApiSale
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public DateTime SaleUtc { get; set; }
}




