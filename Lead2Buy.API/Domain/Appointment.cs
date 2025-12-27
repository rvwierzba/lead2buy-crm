using System;

namespace Lead2Buy.API.Domain
{
    public class Appointment
    {
        public Guid Id { get; set; }

        public Guid LeadId { get; set; }

        public Lead Lead { get; set; } = null!;

        public DateTime ScheduledAt { get; set; }

        public bool? Attended { get; set; }

        public Guid? ResponsibleUserId { get; set; }

        public User? ResponsibleUser { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
