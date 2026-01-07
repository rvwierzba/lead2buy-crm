using Lead2Buy.API.Enums;
using System;

namespace Lead2Buy.API.DTOs.Leads
{
    public class LeadDetailDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;
        public string? Company { get; set; }
        public string Phone { get; set; } = null!;
        public string? Email { get; set; }

        public string? Gender { get; set; }
        public DateTime? BirthDate { get; set; }

        public Guid? SourceId { get; set; }
        public string? SourceName { get; set; }

        public Guid? ResponsibleUserId { get; set; }
        public string? ResponsibleName { get; set; }

        public LeadStatus Status { get; set; }
        public LeadTemperature? Temperature { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? NextActionDate { get; set; }

        public string? Notes { get; set; }

        public string? Cep { get; set; }
        public string? Street { get; set; }
        public string? Number { get; set; }
        public string? Neighborhood { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
    }
}
