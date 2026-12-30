using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class InventoryResponse
{
    public InventoryResponse(int id, int productId, int availableQuantity, int reorderThreshold, DateTime lastUpdatedUtc)
    {
        Id = id;
        ProductId = productId;
        AvailableQuantity = availableQuantity;
        ReorderThreshold = reorderThreshold;
        LastUpdatedUtc = lastUpdatedUtc;
    }

    public int Id { get; set; }
    public int ProductId { get; set; }
    public int AvailableQuantity { get; set; }
    public int ReorderThreshold { get; set; }
    public DateTime LastUpdatedUtc { get; set; }
}




