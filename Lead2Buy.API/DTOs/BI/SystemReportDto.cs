using System;


namespace Lead2Buy.API.DTOs.BI
{
    public class SystemReportDto
    {
        public double UptimePercent { get; set; }
        public int ErrorsLast24h { get; set; }
    }
}