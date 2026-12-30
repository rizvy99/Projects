using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereAPI.DTOs;
using ShopSphereAPI.Mappings;
using ShopSphereBLL.Service;
using ShopSphereDAL.Models;

namespace ShopSphereAPI.Controllers;

[ApiController]
[Route("api/deliveries")]
[Authorize]
public class DeliveriesController : ControllerBase
{
    private readonly IDeliveryService _deliveries;

    public DeliveriesController(IDeliveryService deliveries)
    {
        _deliveries = deliveries;
    }

    [HttpGet("mine")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<IReadOnlyList<DeliveryResponse>>> GetMine() =>
        Ok((await _deliveries.GetForCustomerAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!)).Select(ApiMapper.ToResponse).ToArray());

    [HttpGet]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<ActionResult<IReadOnlyList<DeliveryResponse>>> GetAll() =>
        Ok((await _deliveries.GetAllAsync()).Select(ApiMapper.ToResponse).ToArray());

    [HttpPut("orders/{orderId:int}/schedule")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<ActionResult<DeliveryResponse>> Schedule(int orderId, ScheduleDeliveryRequest request)
    {
        var delivery = await _deliveries.ScheduleAsync(orderId, request.PickupUtc!.Value, request.ExpectedDeliveryUtc, request.Notes);
        return Ok(ApiMapper.ToResponse(delivery));
    }

    [HttpPut("{deliveryId:int}/status")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<ActionResult<DeliveryResponse>> UpdateStatus(int deliveryId, UpdateDeliveryRequest request)
    {
        var delivery = await _deliveries.UpdateStatusAsync(deliveryId, request.Status, request.DeliveredUtc, request.Notes);
        return Ok(ApiMapper.ToResponse(delivery));
    }
}



