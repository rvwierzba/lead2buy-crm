using System;

namespace Lead2Buy.API.DTOs.Users
{
    public class UserListDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public bool isActive { get; set; }
    }
}
