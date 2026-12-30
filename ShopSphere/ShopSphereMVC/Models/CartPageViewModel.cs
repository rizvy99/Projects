using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class CartPageViewModel
{
    public IReadOnlyList<CartLineViewModel> Items { get; set; } = new List<CartLineViewModel>();
    public decimal Subtotal => Items.Sum(i => i.LineTotal);
    public bool IsGuestCart { get; set; }
}




