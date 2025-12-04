using System.ComponentModel.DataAnnotations;
using System;


namespace Lead2Buy.API.DTOs.Interaction
{
    public class CreateInteractionDto
    {
        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty; // Ex: "Ligação", "E-mail"

        [Required]
        public string Notes { get; set; } = string.Empty;
    }
}