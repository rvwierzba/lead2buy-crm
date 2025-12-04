using System.ComponentModel.DataAnnotations;
using System;


namespace Lead2Buy.API.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; } = new Guid();

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<CrmTask> Tasks { get; set; } = new();
        public List<ChatJob> ChatJobs { get; set; } = new();

        /// <summary>
        /// Indica se o usuário é administrador.
        /// </summary>
        public bool IsAdmin { get; set; } = false;

        /// <summary>
        /// Papel derivado para facilitar uso em JWT e controllers.
        /// </summary>
        public string Role => IsAdmin ? "Admin" : "User";
    }
}
