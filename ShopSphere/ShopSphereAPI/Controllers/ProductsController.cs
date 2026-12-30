using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereAPI.DTOs;
using ShopSphereAPI.Mappings;
using ShopSphereBLL.Service;
using ShopSphereDAL.Models;

namespace ShopSphereAPI.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;

    public ProductsController(IProductService products)
    {
        _products = products;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PagedResponse<ProductResponse>>> GetAll([FromQuery] string? search, [FromQuery] int? categoryId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 12)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var items = User.IsInRole("Admin") ? await _products.GetAllAsync() : await _products.GetActiveProductsAsync();
        if (!string.IsNullOrWhiteSpace(search))
            items = items.Where(p => p.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase) || p.Sku.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)).ToArray();
        if (categoryId.HasValue) items = items.Where(p => p.CategoryId == categoryId.Value).ToArray();
        var total = items.Count;
        return Ok(new PagedResponse<ProductResponse>(items.Skip((page - 1) * pageSize).Take(pageSize).Select(ApiMapper.ToResponse).ToArray(), page, pageSize, total));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        var product = await _products.GetByIdAsync(id);
        if (product == null || (!product.IsActive && !User.IsInRole("Admin"))) return NotFound();
        return Ok(ApiMapper.ToResponse(product));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(ProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Sku = request.Sku,
            Price = request.Price,
            ImageUrl = request.ImageUrl,
            CategoryId = request.CategoryId
        };
        product = await _products.CreateAsync(product, request.InitialStock);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ApiMapper.ToResponse(product));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductRequest request)
    {
        var updated = await _products.UpdateAsync(id, new Product
        {
            Name = request.Name,
            Description = request.Description,
            Sku = request.Sku,
            Price = request.Price,
            ImageUrl = request.ImageUrl,
            CategoryId = request.CategoryId
        });
        return updated ? NoContent() : NotFound();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Deactivate(int id) => await _products.DeactivateAsync(id) ? NoContent() : NotFound();
}



