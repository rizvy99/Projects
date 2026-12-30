using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereAPI.DTOs;
using ShopSphereAPI.Mappings;
using ShopSphereBLL.Service;

namespace ShopSphereAPI.Controllers;

[ApiController]
[Route("api/sales")]
[Authorize(Roles = "Admin")]
public class SalesController : ControllerBase
{
    private readonly ISalesService _sales;

    public SalesController(ISalesService sales)
    {
        _sales = sales;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SaleResponse>>> Get([FromQuery] DateTime? fromUtc, [FromQuery] DateTime? toUtc)
    {
        if (fromUtc.HasValue && toUtc.HasValue && fromUtc >= toUtc) return BadRequest("fromUtc must be earlier than toUtc.");
        return Ok((await _sales.GetAsync(fromUtc, toUtc)).Select(ApiMapper.ToResponse).ToArray());
    }

    [HttpGet("summary")]
    public async Task<ActionResult<object>> Summary([FromQuery] DateTime? fromUtc, [FromQuery] DateTime? toUtc)
    {
        if (fromUtc.HasValue && toUtc.HasValue && fromUtc >= toUtc) return BadRequest("fromUtc must be earlier than toUtc.");
        var items = await _sales.GetAsync(fromUtc, toUtc);
        return Ok(new { count = items.Count, total = items.Sum(x => x.Amount) });
    }
}



