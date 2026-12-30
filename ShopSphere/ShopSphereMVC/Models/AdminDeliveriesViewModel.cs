using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class AdminDeliveriesViewModel
{
    public IReadOnlyList<ApiDelivery> Deliveries { get; set; } = new List<ApiDelivery>();
    public IReadOnlyList<ApiOrder> Orders { get; set; } = new List<ApiOrder>();
}




