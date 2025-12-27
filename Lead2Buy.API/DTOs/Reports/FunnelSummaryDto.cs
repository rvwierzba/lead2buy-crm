namespace Lead2Buy.API.DTOs.Reports
{
    public class FunnelSummaryDto
    {
        public int TotalLeads { get; set; }
        public int Opportunities { get; set; }
        public int Converted { get; set; }

        public double EfficiencyLeadToOpp { get; set; }
        public double EfficiencyOppToSale { get; set; }
        public double EfficiencyGlobal { get; set; }

        public decimal PotentialRevenue { get; set; }
        public decimal Revenue { get; set; }
        public decimal Ticket { get; set; }
    }
}
