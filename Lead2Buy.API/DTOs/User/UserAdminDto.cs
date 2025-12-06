using System;

namespace Lead2Buy.API.DTOs.User
{
    /// <summary>
    /// Representa um usuário listado ou gerenciado pelo administrador.
    /// </summary>
    public class UserAdminDto
    {
        public Guid Id { get; set; }

        /// <summary>
        /// Nome do usuário.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// E-mail do usuário.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Papel do usuário: "Admin" ou "User".
        /// </summary>
        public string Role { get; set; } = "User";

        /// <summary>
        /// Indica se o usuário é administrador.
        /// </summary>
        public bool IsAdmin => Role == "Admin";
    }
}
