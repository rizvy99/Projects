using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereAPI.DTOs;
using ShopSphereAPI.Mappings;
using ShopSphereBLL.Service;

namespace ShopSphereAPI.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    [Authorize(Roles = "Customer")]
    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Place(PlaceOrderRequest request)
    {
        var order = await _orders.PlaceOrderAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, request.ShippingAddress,
            request.ContactPhone, request.Items.Select(x => new OrderLineRequest(x.ProductId, x.Quantity)).ToArray());
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, ApiMapper.ToResponse(order));
    }

    [Authorize(Roles = "Customer")]
    [HttpGet("mine")]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetMine() =>
        Ok((await _orders.GetForCustomerAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!)).Select(ApiMapper.ToResponse).ToArray());

    [Authorize(Roles = "Admin,Staff,Customer")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponse>> GetById(int id)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order == null) return NotFound();
        if (User.IsInRole("Customer") && order.CustomerId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return NotFound();
        return Ok(ApiMapper.ToResponse(order));
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetAll() =>
        Ok((await _orders.GetAllAsync()).Select(ApiMapper.ToResponse).ToArray());

    [Authorize(Roles = "Admin,Staff")]
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusRequest request)
    {
        await _orders.UpdateStatusAsync(id, request.Status);
        return NoContent();
    }
}



