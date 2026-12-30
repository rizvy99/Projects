using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace ShopSphereDAL.Models;

public class Address
{
    public int Id { get; set; }
    [Required]
    public string CustomerId { get; set; } = string.Empty;
    public ApplicationUser Customer { get; set; } = null!;
    [Required]
    [StringLength(100)]
    public string Label { get; set; } = "Home";
    [Required]
    [StringLength(250)]
    public string Line1 { get; set; } = string.Empty;
    [StringLength(250)]
    public string? Line2 { get; set; }
    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;
    [StringLength(100)]
    public string? Region { get; set; }
    [StringLength(20)]
    public string? PostalCode { get; set; }
    [StringLength(100)]
    public string Country { get; set; } = "Bangladesh";
}




