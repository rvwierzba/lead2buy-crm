using System;

namespace Lead2Buy.API.DTOs.Leads
{
    public class LeadDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }   
        public string? Email { get; set; }
        public string? Source { get; set; }
        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public string? Cep { get; set; }
        public string? Street { get; set; }
        public string? Number { get; set; }
        public string? Neighborhood { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }

        public string? Interest { get; set; }
        public string? Observations { get; set; }

        public Guid FunnelStageId { get; set; }
        public string? FunnelStageName { get; set; }

        public Guid? ResponsibleUserId { get; set; }
        public string? ResponsibleUserName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
