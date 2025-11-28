namespace Lead2Buy.API.DTOs.BI
{
    /// <summary>
    /// Relatório administrativo consolidado.
    /// </summary>
    public class AdminReportsOverviewDto
    {
        public UsersReportDto UsersReport { get; set; } = new();
        public SystemReportDto SystemReport { get; set; } = new();
        public PerformanceReportDto PerformanceReport { get; set; } = new();
    }

    public class UsersReportDto
    {
        public int Total { get; set; }
        public int Active { get; set; }
    }

    public class SystemReportDto
    {
        public double UptimePercent { get; set; }
        public int ErrorsLast24h { get; set; }
    }

    public class PerformanceReportDto
    {
        public int TotalLeads { get; set; }
        public double Conversions { get; set; }
    }
}
