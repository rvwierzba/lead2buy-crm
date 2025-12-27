using System;

namespace Lead2Buy.API.DTOs.ConvertedClients
{
    public class ConvertedClientDetailDto
    {
        public Guid Id { get; set; }

        public Guid LeadId { get; set; }
        public string LeadName { get; set; } = null!;
        public string LeadPhone { get; set; } = null!;
        public string? LeadEmail { get; set; }

        public DateTime ClosedAt { get; set; }
        public decimal PaidValue { get; set; }
        public decimal? TicketValue { get; set; }
        public string? Notes { get; set; }
    }
}
