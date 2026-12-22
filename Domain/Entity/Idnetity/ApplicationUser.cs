using Domain.Entity.Model.User;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entity.Idnetity
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAtUtc { get; set; }

        public UserDetails? Details { get; set; }

    }
}
