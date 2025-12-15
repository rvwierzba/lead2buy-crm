using System.ComponentModel.DataAnnotations;
using System;

namespace Lead2Buy.API.Models
{
    public class Lead
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty; // ✅ ALTERADO

        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(50)]
        public string? Source { get; set; }

        [MaxLength(20)]
        public string? Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        // Endereço
        [MaxLength(9)]
        public string? Cep { get; set; }

        [MaxLength(200)]
        public string? Street { get; set; }

        [MaxLength(20)]
        public string? Number { get; set; }

        [MaxLength(100)]
        public string? Neighborhood { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(2)]
        public string? State { get; set; }

        public string? Interest { get; set; }

        public string? Observations { get; set; }

        // Funil
        public Guid FunnelStageId { get; set; }
        public FunnelStage? FunnelStage { get; set; }

        // Responsável
        public Guid? ResponsibleUserId { get; set; }
        public User? ResponsibleUser { get; set; }

        // Metadados
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relacionamentos
        public List<Interaction> Interactions { get; set; } = new();
        public List<CrmTask> Tasks { get; set; } = new();
    }
}
