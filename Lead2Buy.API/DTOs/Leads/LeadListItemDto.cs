using Lead2Buy.API.Enums;
using System;

namespace Lead2Buy.API.DTOs.Leads
{
    public class LeadListItemDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;
        public string? Company { get; set; }
        public string Phone { get; set; } = null!;
        public string? Email { get; set; }

        public string? SourceName { get; set; }
        public string? ResponsibleName { get; set; }

        public LeadStatus Status { get; set; }
        public LeadTemperature? Temperature { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? NextActionDate { get; set; }
    }
}
