namespace Lead2Buy.API.DTOs.Dashboard
{
    public class DashboardOverviewDto
    {
        public int TotalLeads { get; set; }
        public int TotalOpportunities { get; set; }
        public int TotalConvertedClients { get; set; }

        public int ActionsPendingToday { get; set; }
        public int ActionsOverdue { get; set; }
        public int AppointmentsToday { get; set; }

        public List<LeadsByTemperatureDto> LeadsByTemperature { get; set; } = new();
        public List<LeadsBySourceDto> LeadsBySource { get; set; } = new();
        public List<LeadsByResponsibleDto> LeadsByResponsible { get; set; } = new();
    }
}
