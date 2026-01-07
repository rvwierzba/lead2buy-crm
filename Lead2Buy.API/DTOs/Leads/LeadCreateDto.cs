using Lead2Buy.API.Enums;

namespace Lead2Buy.API.DTOs.Leads
{
    public class LeadCreateDto
    {
        public string Name { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Email { get; set; }
        public string? Company { get; set; }

        public string? Gender { get; set; }          // "Masculino", "Feminino", etc.
        public DateTime? BirthDate { get; set; }

        public Guid? SourceId { get; set; }          // Origem (Facebook, Instagram, etc.)
        public Guid? ResponsibleUserId { get; set; } // Responsável

        public LeadStatus Status { get; set; } = LeadStatus.Novo;
        public LeadTemperature? Temperature { get; set; }

        public DateTime? NextActionDate { get; set; }

        public string? Notes { get; set; }

        // Endereço (opcional)
        public string? Cep { get; set; }
        public string? Street { get; set; }
        public string? Number { get; set; }
        public string? Neighborhood { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
    }
}
