using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereAPI.DTOs;
using ShopSphereAPI.Mappings;
using ShopSphereBLL.Service;

namespace ShopSphereAPI.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize(Roles = "Customer")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private string CustomerId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<CartResponse>> Get() => Ok(ApiMapper.ToResponse(await _cartService.GetAsync(CustomerId)));

    [HttpPost("items")]
    public async Task<IActionResult> Add(AddCartItemRequest request)
    {
        await _cartService.AddAsync(CustomerId, request.ProductId, request.Quantity);
        return NoContent();
    }

    [HttpPut("items/{productId:int}")]
    public async Task<IActionResult> Update(int productId, UpdateCartItemRequest request)
    {
        await _cartService.UpdateQuantityAsync(CustomerId, productId, request.Quantity);
        return NoContent();
    }

    [HttpDelete("items/{productId:int}")]
    public async Task<IActionResult> Remove(int productId)
    {
        await _cartService.RemoveAsync(CustomerId, productId);
        return NoContent();
    }
}



