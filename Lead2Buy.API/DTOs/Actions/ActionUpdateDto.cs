using Lead2Buy.API.Enums;

namespace Lead2Buy.API.DTOs.Actions
{
    public class ActionUpdateDto
    {
        public ActionType Type { get; set; }

        public ActionStatus Status { get; set; }

        public DateTime? ScheduledFor { get; set; }

        public DateTime? CompletedAt { get; set; }

        public Guid? ResponsibleUserId { get; set; }

        public string? Notes { get; set; }
    }
}
