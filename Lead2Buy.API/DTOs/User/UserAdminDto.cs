using System;

namespace Lead2Buy.API.DTOs.User
{
    /// <summary>
    /// Representa um usuário listado ou gerenciado pelo administrador.
    /// </summary>
    public class UserAdminDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // "Admin" ou "User"
    }
}
