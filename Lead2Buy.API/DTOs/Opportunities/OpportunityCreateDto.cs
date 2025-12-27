using System;

namespace Lead2Buy.API.DTOs.Opportunities
{
    public class OpportunityCreateDto
    {
        public Guid LeadId { get; set; }
        public DateTime? ProposalDate { get; set; }
        public decimal? TicketValue { get; set; }
        public string? Notes { get; set; }
    }
}
