using Lead2Buy.API.Enums;
using Lead2Buy.API.Domain;
using System;

namespace Lead2Buy.API.DTOs.Calendar
{
    public class CalendarActionItemDto
    {
        public Guid ActionId { get; set; }

        public Guid LeadId { get; set; }
        public string LeadName { get; set; } = null!;
        public string LeadPhone { get; set; } = null!;
        public string? LeadEmail { get; set; }

        public ActionType Type { get; set; }
        public ActionStatus Status { get; set; }

        public DateTime? ScheduledFor { get; set; }

        public Guid? ResponsibleUserId { get; set; }
        public string? ResponsibleName { get; set; }

        public LeadTemperature? Temperature { get; set; }
    }
}
