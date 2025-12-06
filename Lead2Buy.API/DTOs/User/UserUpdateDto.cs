using System.ComponentModel.DataAnnotations;

namespace Lead2Buy.API.DTOs.User
{
    /// <summary>
    /// DTO usado para atualização de dados de usuário.
    /// </summary>
    public class UserUpdateDto
    {
        [Required]
        [MinLength(2)]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Nova senha opcional. Se informada, será atualizada.
        /// </summary>
        [MinLength(6)]
        [MaxLength(50)]
        public string? Password { get; set; }
    }
}
