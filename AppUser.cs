using Microsoft.AspNetCore.Identity;

namespace EventSphere360.API.Models;

public class AppUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
}
