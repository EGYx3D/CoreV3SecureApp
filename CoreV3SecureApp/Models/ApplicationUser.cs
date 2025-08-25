using Microsoft.AspNetCore.Identity;

namespace CoreV3SecureApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
