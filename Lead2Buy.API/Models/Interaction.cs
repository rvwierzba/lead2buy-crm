using System.ComponentModel.DataAnnotations;
using System;


namespace Lead2Buy.API.Models
{
    public class Interaction
    {
        public Guid Id { get; set; } = new Guid();

        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty; // Ex: "Ligação", "E-mail", "Reunião"

        public string Notes { get; set; } = string.Empty; // Anotações sobre a interação

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // --- Chave Estrangeira para o Contato ---
        public Guid ContactId { get; set; }
        public Contact? Contact { get; set; }
    }
}