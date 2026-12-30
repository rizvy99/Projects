using System.ComponentModel.DataAnnotations;
namespace ShopSphereMVC.Models;

public class ApiAuthResponse
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresUtc { get; set; }
    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
}




