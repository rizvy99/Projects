using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereAPI.DTOs;
using ShopSphereAPI.Mappings;
using ShopSphereBLL.Service;
using ShopSphereDAL.Models;

namespace ShopSphereAPI.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categories;

    public CategoriesController(ICategoryService categories)
    {
        _categories = categories;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetAll() =>
        Ok((await _categories.GetAllAsync(User.IsInRole("Admin"))).Select(ApiMapper.ToResponse).ToArray());

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryResponse>> GetById(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category == null || (!category.IsActive && !User.IsInRole("Admin"))) return NotFound();
        return Ok(ApiMapper.ToResponse(category));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(CategoryRequest request)
    {
        var category = await _categories.CreateAsync(new Category { Name = request.Name, Description = request.Description });
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, ApiMapper.ToResponse(category));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CategoryRequest request) =>
        await _categories.UpdateAsync(id, request.Name, request.Description) ? NoContent() : NotFound();

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Deactivate(int id) => await _categories.DeactivateAsync(id) ? NoContent() : NotFound();
}



