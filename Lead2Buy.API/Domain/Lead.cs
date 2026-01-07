using Lead2Buy.API.Enums;
using System;

namespace Lead2Buy.API.Domain
{
    public class Lead
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public string? Email { get; set; }

        public string? Gender { get; set; }

        public DateTime? BirthDate { get; set; }

        public Guid? SourceId { get; set; }

        public LeadSource? Source { get; set; }

        public Guid? ResponsibleUserId { get; set; }

        public User? ResponsibleUser { get; set; }

        public string? Company { get; set; }

        public LeadStatus Status { get; set; } = LeadStatus.Novo;

        public LeadTemperature? Temperature { get; set; }

        public DateTime? NextActionDate { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public Address? Address { get; set; }

        public ICollection<Interaction> Interactions { get; set; } = new List<Interaction>();

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        public ICollection<ActionItem> Actions { get; set; } = new List<ActionItem>();

        public Opportunity? Opportunity { get; set; }

        public ConvertedClient? ConvertedClient { get; set; }
    }
}
