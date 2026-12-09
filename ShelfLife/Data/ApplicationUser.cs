using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ShelfLife.Data;

// Extends the built-in Identity user (AspNetUsers table) with ShelfLife's own fields.
public class ApplicationUser : IdentityUser
{
    // The report says registration needs a name.
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;
}