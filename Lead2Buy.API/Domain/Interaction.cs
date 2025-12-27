using Lead2Buy.API.Enums;
using System;

namespace Lead2Buy.API.Domain
{
    public class Interaction
    {
        public Guid Id { get; set; }

        public Guid LeadId { get; set; }

        public Lead Lead { get; set; } = null!;

        public InteractionType Type { get; set; }

        public string Result { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
