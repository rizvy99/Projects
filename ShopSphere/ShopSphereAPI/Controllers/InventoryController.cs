using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereAPI.DTOs;
using ShopSphereAPI.Mappings;
using ShopSphereBLL.Service;

namespace ShopSphereAPI.Controllers;

[ApiController]
[Route("api/inventory")]
[Authorize(Roles = "Admin,Staff")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventory;

    public InventoryController(IInventoryService inventory)
    {
        _inventory = inventory;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InventoryResponse>>> GetAll() =>
        Ok((await _inventory.GetAllAsync()).Select(ApiMapper.ToResponse).ToArray());

    [HttpGet("{productId:int}")]
    public async Task<ActionResult<InventoryResponse>> GetByProductId(int productId)
    {
        var item = await _inventory.GetByProductIdAsync(productId);
        return item == null ? NotFound() : Ok(ApiMapper.ToResponse(item));
    }

    [HttpGet("transactions")]
    public async Task<ActionResult<IReadOnlyList<InventoryTransactionResponse>>> GetTransactions([FromQuery] int? productId) =>
        Ok((await _inventory.GetTransactionsAsync(productId)).Select(ApiMapper.ToResponse).ToArray());

    [HttpPost("{productId:int}/adjustments")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Adjust(int productId, StockAdjustmentRequest request)
    {
        await _inventory.AdjustStockAsync(productId, request.QuantityChange, request.Reason);
        return NoContent();
    }
}



