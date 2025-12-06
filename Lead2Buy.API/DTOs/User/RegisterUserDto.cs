using System.ComponentModel.DataAnnotations;

namespace Lead2Buy.API.DTOs.User
{
    public class RegisterUserDto
    {
        [Required]
        [MinLength(2)]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        [MaxLength(50)]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Opcional: permite criar usuário já como admin.
        /// Se não informado, assume false.
        /// </summary>
        public bool IsAdmin { get; set; } = false;
    }
}
