using System;

namespace Lead2Buy.API.Domain
{
    public class Opportunity
    {
        public Guid Id { get; set; }

        public Guid LeadId { get; set; }

        public Lead Lead { get; set; } = null!;

        public DateTime? ProposalDate { get; set; }

        public decimal? TicketValue { get; set; }

        public string? Notes { get; set; }
    }
}
