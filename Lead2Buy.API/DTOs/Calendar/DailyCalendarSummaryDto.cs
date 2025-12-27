using System;
using Lead2Buy.API.Enums;

namespace Lead2Buy.API.DTOs.Calendar
{
    public class DailyCalendarSummaryDto
    {
        public DateTime Date { get; set; }

        public Guid? ResponsibleUserId { get; set; }
        public string? ResponsibleName { get; set; }

        public int TotalActions { get; set; }
        public int TotalPendingActions { get; set; }
        public int TotalCompletedActions { get; set; }
        public int TotalOverdueActions { get; set; }

        public int TotalAppointments { get; set; }
        public int TotalAttendedAppointments { get; set; }
        public int TotalNotAttendedAppointments { get; set; }

        public int HotLeadsCount { get; set; }
        public int WarmLeadsCount { get; set; }
        public int ColdLeadsCount { get; set; }
    }
}
