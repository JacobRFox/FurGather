using Microsoft.AspNetCore.Identity;

namespace FurGather.Core.Models
{
    public enum UserRole
    {
        Admin,
        User
    }

    public class ApplicationUser : IdentityUser
    {
        public string? DisplayName { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? Country { get; set;}
        public string? City { get; set; }
        public string? State { get; set; }
        public UserRole Role { get; set; } = UserRole.User;
    }
}
