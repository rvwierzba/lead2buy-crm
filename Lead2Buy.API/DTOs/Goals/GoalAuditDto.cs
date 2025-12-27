using System;

namespace Lead2Buy.API.DTOs.Goals
{
    public class GoalAuditDto
    {
        public Guid Id { get; set; }
        public Guid? GoalId { get; set; }
        public Guid? UserId { get; set; }
        public Guid ActorId { get; set; }

        public string Action { get; set; }   // create | update | delete
        public string Type { get; set; }     // Individual | Team
        public string Period { get; set; }

        public object Before { get; set; }
        public object After { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
