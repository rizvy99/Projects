using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereAPI.DTOs;
using ShopSphereAPI.Mappings;
using ShopSphereBLL.Service;

namespace ShopSphereAPI.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _payments;
    private readonly IOrderService _orders;

    public PaymentsController(IPaymentService payments, IOrderService orders)
    {
        _payments = payments;
        _orders = orders;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<ActionResult<IReadOnlyList<PaymentResponse>>> GetAll() =>
        Ok((await _payments.GetAllAsync()).Select(ApiMapper.ToResponse).ToArray());

    [HttpPut("{paymentId:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int paymentId, UpdatePaymentStatusRequest request)
    {
        await _payments.UpdateStatusAsync(paymentId, request.Status);
        return NoContent();
    }

    [HttpPost("orders/{orderId:int}")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<PaymentResponse>> Process(int orderId, DemoPaymentRequestDto request)
    {
        var order = await _orders.GetByIdAsync(orderId);
        if (order == null || order.CustomerId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return NotFound();
        var result = await _payments.ProcessDemoAsync(orderId, new DemoPaymentRequest(request.Amount, request.Method, request.SimulateSuccess));
        return Ok(ApiMapper.ToResponse(result));
    }

    [HttpGet("orders/{orderId:int}")]
    [Authorize(Roles = "Admin,Staff,Customer")]
    public async Task<ActionResult<PaymentResponse>> GetForOrder(int orderId)
    {
        var order = await _orders.GetByIdAsync(orderId);
        if (order == null) return NotFound();
        if (User.IsInRole("Customer") && order.CustomerId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return NotFound();
        var payment = await _payments.GetLatestForOrderAsync(orderId);
        return payment == null ? NotFound() : Ok(ApiMapper.ToResponse(payment));
    }
}



