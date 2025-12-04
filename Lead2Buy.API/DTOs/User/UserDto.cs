using System;

namespace Lead2Buy.API.DTOs.User
{
    /// <summary>
    /// Representa um usuário do sistema.
    /// </summary>
    public class UserDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public string Role { get; set; } = "User";


    }


}
