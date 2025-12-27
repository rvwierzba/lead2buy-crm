using Lead2Buy.API.Enums;
using System;

namespace Lead2Buy.API.DTOs.Actions
{
    public class ActionDetailDto
    {
        public Guid Id { get; set; }

        public Guid LeadId { get; set; }
        public string LeadName { get; set; } = null!;
        public string LeadPhone { get; set; } = null!;
        public string? LeadEmail { get; set; }

        public ActionType Type { get; set; }
        public ActionStatus Status { get; set; }

        public DateTime? ScheduledFor { get; set; }
        public DateTime? CompletedAt { get; set; }

        public Guid? ResponsibleUserId { get; set; }
        public string? ResponsibleName { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
