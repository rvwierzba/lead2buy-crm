using Lead2Buy.API.Enums;
using System;

namespace Lead2Buy.API.Domain
{
    public class User
    {
        public Guid Id { get; set; }

        public string FullName { get; set; } = null!;

        public string CompanyName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public UserRole Role { get; set; } = UserRole.User;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public Guid CompanyId { get; set; }
        
        public Company Company { get; set; } = null!;
    }
}
