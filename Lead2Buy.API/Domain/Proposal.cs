using System;

namespace Lead2Buy.API.Domain
{
    public class Proposal
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid LeadId { get; set; }
        public Lead Lead { get; set; } = null!;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Value { get; set; }
        public string Status { get; set; } = "Draft"; // Draft, Sent, Accepted, Rejected
        public DateTime? ValidUntil { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
