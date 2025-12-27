namespace Lead2Buy.API.DTOs.Calendar
{
    public class DailyCalendarDto
    {
        public DailyCalendarSummaryDto Summary { get; set; } = null!;
        public List<CalendarActionItemDto> Actions { get; set; } = new();
        public List<CalendarAppointmentItemDto> Appointments { get; set; } = new();
    }
}
