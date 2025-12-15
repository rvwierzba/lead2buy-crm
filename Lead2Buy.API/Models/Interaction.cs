using System;

namespace Lead2Buy.API.Models
{
    public class Interaction
    {
        public Guid Id { get; set; }

        public Guid LeadId { get; set; }
        public Lead Lead { get; set; } = null!;

        public string Type { get; set; } = string.Empty;
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
