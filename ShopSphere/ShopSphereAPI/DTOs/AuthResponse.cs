using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class AuthResponse
{
    public AuthResponse(string userId, string email, string? displayName, string accessToken, DateTime expiresUtc, IReadOnlyList<string> roles)
    {
        UserId = userId;
        Email = email;
        DisplayName = displayName;
        AccessToken = accessToken;
        ExpiresUtc = expiresUtc;
        Roles = roles;
    }

    public string UserId { get; set; }
    public string Email { get; set; }
    public string? DisplayName { get; set; }
    public string AccessToken { get; set; }
    public DateTime ExpiresUtc { get; set; }
    public IReadOnlyList<string> Roles { get; set; }
}




