using System;

namespace Lead2Buy.API.DTOs.Attendance
{
    public class AttendanceDto
    {
        public bool Attended { get; set; }

        public string? NextObjective { get; set; } // Reagendar, Outro objetivo, etc.

        public DateTime? NextInteractionDate { get; set; }

        public Guid? ResponsibleUserId { get; set; }
    }
}
