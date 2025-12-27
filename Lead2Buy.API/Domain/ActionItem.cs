using Lead2Buy.API.Enums;
using System;

namespace Lead2Buy.API.Domain
{
    public class ActionItem
    {
        public Guid Id { get; set; }

        public Guid LeadId { get; set; }

        public Lead Lead { get; set; } = null!;

        public ActionType Type { get; set; }

        public ActionStatus Status { get; set; } = ActionStatus.Pending;

        public DateTime? ScheduledFor { get; set; }

        public DateTime? CompletedAt { get; set; }

        public Guid? ResponsibleUserId { get; set; }

        public User? ResponsibleUser { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
