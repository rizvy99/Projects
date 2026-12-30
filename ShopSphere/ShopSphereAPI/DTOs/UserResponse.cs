using System.ComponentModel.DataAnnotations;
using ShopSphereDAL.Models;
namespace ShopSphereAPI.DTOs;

public class UserResponse
{
    public UserResponse(string id, string email, string? displayName, bool isActive, IReadOnlyList<string> roles)
    {
        Id = id;
        Email = email;
        DisplayName = displayName;
        IsActive = isActive;
        Roles = roles;
    }

    public string Id { get; set; }
    public string Email { get; set; }
    public string? DisplayName { get; set; }
    public bool IsActive { get; set; }
    public IReadOnlyList<string> Roles { get; set; }
}




