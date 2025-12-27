using System;

namespace Lead2Buy.API.DTOs.Users
{
    public class UserListItemDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string CompanyName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
