using System.ComponentModel.DataAnnotations;

namespace Lead2Buy.API.DTOs.User
{
    /// <summary>
    /// DTO usado para criação de um novo Administrador.
    /// </summary>
    public class CreateAdminDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare("Password", ErrorMessage = "As senhas não coincidem.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
