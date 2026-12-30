using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphereAPI.DTOs;
using ShopSphereBLL.Service;

namespace ShopSphereAPI.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IUserAdminService _users;

    public UsersController(IUserAdminService users)
    {
        _users = users;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetAll() =>
        Ok((await _users.GetAllAsync()).Select(u => new UserResponse(u.Id, u.Email, u.DisplayName, u.IsActive, u.Roles)).ToArray());

    [HttpPost("staff")]
    public async Task<ActionResult<UserResponse>> CreateStaff(CreateStaffRequest request)
    {
        var user = await _users.CreateStaffAsync(request.Email, request.DisplayName, request.Password);
        return Ok(new UserResponse(user.Id, user.Email, user.DisplayName, user.IsActive, user.Roles));
    }

    [HttpPut("{id}/active")]
    public async Task<IActionResult> SetActive(string id, SetUserActiveRequest request) =>
        await _users.SetActiveAsync(id, request.IsActive) ? NoContent() : NotFound();
}



