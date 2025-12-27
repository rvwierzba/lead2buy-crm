namespace Lead2Buy.API.DTOs.Opportunities
{
    public class OpportunityUpdateDto
    {
        public DateTime? ProposalDate { get; set; }
        public decimal? TicketValue { get; set; }
        public string? Notes { get; set; }
    }
}
