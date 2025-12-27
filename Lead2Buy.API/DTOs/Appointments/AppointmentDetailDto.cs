using System;

namespace Lead2Buy.API.DTOs.Appointments
{
    public class AppointmentDetailDto
    {
        public Guid Id { get; set; }

        public Guid LeadId { get; set; }
        public string LeadName { get; set; } = null!;
        public string LeadPhone { get; set; } = null!;
        public string? LeadEmail { get; set; }

        public DateTime ScheduledAt { get; set; }
        public bool? Attended { get; set; }

        public Guid? ResponsibleUserId { get; set; }
        public string? ResponsibleName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
