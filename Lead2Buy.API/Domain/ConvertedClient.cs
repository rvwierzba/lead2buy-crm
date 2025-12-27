using System;

namespace Lead2Buy.API.Domain
{
    public class ConvertedClient
    {
        public Guid Id { get; set; }

        public Guid LeadId { get; set; }

        public Lead Lead { get; set; } = null!;

        public DateTime ClosedAt { get; set; }

        public decimal PaidValue { get; set; }

        public decimal? TicketValue { get; set; }

        public string? Notes { get; set; }
    }
}
