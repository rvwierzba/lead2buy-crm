using System;

namespace Lead2Buy.API.DTOs.Appointments
{
    public class AppointmentCreateDto
    {
        public Guid LeadId { get; set; }
        public DateTime ScheduledAt { get; set; }
        public Guid? ResponsibleUserId { get; set; }
    }
}
