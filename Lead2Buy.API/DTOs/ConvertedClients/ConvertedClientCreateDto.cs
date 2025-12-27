using System;

namespace Lead2Buy.API.DTOs.ConvertedClients
{
    public class ConvertedClientCreateDto
    {
        public Guid LeadId { get; set; }
        public DateTime ClosedAt { get; set; }
        public decimal PaidValue { get; set; }
        public decimal? TicketValue { get; set; }
        public string? Notes { get; set; }
    }
}
