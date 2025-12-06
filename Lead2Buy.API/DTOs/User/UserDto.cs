using System;

namespace Lead2Buy.API.DTOs.User
{
    /// <summary>
    /// Representa um usuário do sistema (resposta padrão).
    /// </summary>
    public class UserDto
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
        /// Indica se o usuário é administrador.
        /// </summary>
        public bool IsAdmin { get; set; }

        /// <summary>
        /// Papel do usuário: "Admin" ou "User".
        /// Derivado automaticamente de IsAdmin.
        /// </summary>
        public string Role => IsAdmin ? "Admin" : "User";
    }
}
