using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Portfolio.Infrastructure.Persistence;

/// <summary>
/// Dashboard/admin user. Extends ASP.NET Core Identity's IdentityUser so you get
/// password hashing, lockout, email confirmation, roles, etc. out of the box.
/// Add any custom profile columns here.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [MaxLength(120)]
    public string? DisplayName { get; set; }
}
