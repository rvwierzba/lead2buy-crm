using Lead2Buy.API.Enums;
using System;

namespace Lead2Buy.API.Domain
{
    public class Goal
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid? UserId { get; set; }

        public GoalType Type { get; set; } // agora é enum

        public string Period { get; set; } = "";

        public int Leads { get; set; }
        public int Opportunities { get; set; }
        public int Converted { get; set; }
        public decimal Revenue { get; set; }
        public decimal ConversionRate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }

        // ============================================================
        // MÉTODO NECESSÁRIO PARA AUDITORIA (SNAPSHOT BEFORE)
        // ============================================================
        public Goal Clone()
        {
            return (Goal)this.MemberwiseClone();
        }
    }
}
