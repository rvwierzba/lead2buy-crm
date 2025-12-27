using System;

namespace Lead2Buy.API.DTOs.Appointments
{
    public class AppointmentUpdateDto
    {
        public DateTime ScheduledAt { get; set; }
        public Guid? ResponsibleUserId { get; set; }
    }
}
