using Microsoft.AspNetCore.Identity;

namespace LogiTrack.Models;

public class ApplicationUser : IdentityUser
{
    // Add custom user properties here if needed
    public string? FullName { get; set; }
}
