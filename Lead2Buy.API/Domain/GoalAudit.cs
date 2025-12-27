using System;

namespace Lead2Buy.API.Domain
{
    public class GoalAudit
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid? GoalId { get; set; }
        public Guid? UserId { get; set; }      // dono da meta
        public Guid ActorId { get; set; }      // quem fez a ação

        public string Action { get; set; }     // create | update | delete
        public string Type { get; set; }       // Individual | Team
        public string Period { get; set; }

        public string BeforeJson { get; set; } // snapshot antes
        public string AfterJson { get; set; }  // snapshot depois

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
