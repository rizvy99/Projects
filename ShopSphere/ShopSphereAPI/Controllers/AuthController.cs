using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ShopSphereAPI.DTOs;
using ShopSphereDAL.Models;

namespace ShopSphereAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;

    public AuthController(
        UserManager<ApplicationUser> users,
        SignInManager<ApplicationUser> signInManager,
        IConfiguration configuration)
    {
        _users = users;
        _signInManager = signInManager;
        _configuration = configuration;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var user = new ApplicationUser { UserName = request.Email.Trim(), Email = request.Email.Trim(), DisplayName = request.DisplayName.Trim() };
        var created = await _users.CreateAsync(user, request.Password);
        if (!created.Succeeded)
            return BadRequest(new ValidationProblemDetails(created.Errors.GroupBy(e => e.Code)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray())));
        var role = await _users.AddToRoleAsync(user, "Customer");
        if (!role.Succeeded)
        {
            await _users.DeleteAsync(user);
            return Problem("Customer role is not configured.", statusCode: StatusCodes.Status500InternalServerError);
        }
        return Ok(await CreateTokenAsync(user));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await _users.FindByEmailAsync(request.Email.Trim());
        if (user == null || !user.IsActive || !(await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true)).Succeeded)
            return Unauthorized(new ProblemDetails { Status = StatusCodes.Status401Unauthorized, Title = "Email or password is incorrect." });
        return Ok(await CreateTokenAsync(user));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<AuthResponse>> Me()
    {
        var user = await _users.GetUserAsync(User);
        if (user == null || !user.IsActive) return Unauthorized();
        return Ok(await CreateTokenAsync(user));
    }

    private async Task<AuthResponse> CreateTokenAsync(ApplicationUser user)
    {
        var roles = await _users.GetRolesAsync(user);
        var expires = DateTime.UtcNow.AddMinutes(60);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? user.Email ?? user.Id),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new("display_name", user.DisplayName ?? string.Empty)
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SigningKey"]!));
        var token = new JwtSecurityToken(_configuration["Jwt:Issuer"] ?? "ShopSphereAPI", _configuration["Jwt:Audience"] ?? "ShopSphereMVC",
            claims, expires: expires, signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new AuthResponse(user.Id, user.Email ?? string.Empty, user.DisplayName, new JwtSecurityTokenHandler().WriteToken(token), expires, roles.ToArray());
    }
}



