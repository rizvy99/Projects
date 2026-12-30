using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class ApiCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}




