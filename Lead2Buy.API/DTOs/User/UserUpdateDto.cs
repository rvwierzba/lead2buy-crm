using System;


namespace Lead2Buy.API.DTOs.User
{
    /// <summary>
    /// DTO usado para atualização de dados de usuário.
    /// </summary>
    public class UserUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
