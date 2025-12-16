using System;


namespace Lead2Buy.API.Models
{
    public class UserActivity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        // ✅ Agora tudo é LEAD, não mais CONTACT
        public Guid LeadId { get; set; }
        public Lead Lead { get; set; } = default!;

        public DateTime OccurredAt { get; set; }

        // ex: "StageChanged", "InteractionAdded", "TaskCompleted"
        public string ActionType { get; set; } = string.Empty;

        public string? Details { get; set; }
    }
}