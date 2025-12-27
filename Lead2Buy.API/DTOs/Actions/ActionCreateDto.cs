using Lead2Buy.API.Enums;
using System;

namespace Lead2Buy.API.DTOs.Actions
{
    public class ActionCreateDto
    {
        public Guid LeadId { get; set; }

        public ActionType Type { get; set; }

        public DateTime? ScheduledFor { get; set; }

        public Guid? ResponsibleUserId { get; set; }

        public string? Notes { get; set; }
    }
}
