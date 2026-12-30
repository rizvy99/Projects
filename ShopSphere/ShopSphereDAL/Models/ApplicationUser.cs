using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace ShopSphereDAL.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(120)]
    public string? DisplayName { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}




