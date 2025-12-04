using System;


namespace Lead2Buy.API.DTOs.BI
{
    /// <summary>
    /// Performance de uma campanha de marketing.
    /// </summary>
    public class CampaignPerformanceDto
    {
        public Guid CampaignId { get; set; }
        public int LeadsCount { get; set; }
        public double ConversionRate { get; set; }
        public string Campaign { get; set; } = string.Empty;
        public int Conversions { get; set; }
    }
}
