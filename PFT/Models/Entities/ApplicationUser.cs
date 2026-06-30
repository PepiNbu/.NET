using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PFT.Models.Entities;

public class ApplicationUser : IdentityUser
{
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;
}
