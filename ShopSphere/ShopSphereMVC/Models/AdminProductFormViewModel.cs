using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class AdminProductFormViewModel
{
    public int? Id { get; set; }
    [Required]
    [StringLength(160, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    [StringLength(2000)]
    public string? Description { get; set; }
    [Required]
    [StringLength(40, MinimumLength = 2)]
    public string Sku { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal Price { get; set; }
    [StringLength(500)]
    public string? ImageUrl { get; set; }
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
    [Range(0, int.MaxValue)]
    public int InitialStock { get; set; }
    public IReadOnlyList<ApiCategory> Categories { get; set; } = new List<ApiCategory>();
}




