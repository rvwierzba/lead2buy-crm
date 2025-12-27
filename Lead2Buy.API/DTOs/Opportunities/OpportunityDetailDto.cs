using System;

namespace Lead2Buy.API.DTOs.Opportunities
{
    public class OpportunityDetailDto
    {
        public Guid Id { get; set; }

        public Guid LeadId { get; set; }
        public string LeadName { get; set; } = null!;
        public string LeadPhone { get; set; } = null!;
        public string? LeadEmail { get; set; }

        public DateTime? ProposalDate { get; set; }
        public decimal? TicketValue { get; set; }
        public string? Notes { get; set; }
    }
}
