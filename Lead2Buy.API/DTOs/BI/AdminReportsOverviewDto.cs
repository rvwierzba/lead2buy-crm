using System;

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
        public int TotalLeads { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public double CompletionRate { get; set; }
    }




}
