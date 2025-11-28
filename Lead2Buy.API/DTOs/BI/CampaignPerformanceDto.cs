namespace Lead2Buy.API.DTOs.BI
{
    /// <summary>
    /// Performance de uma campanha de marketing.
    /// </summary>
    public class CampaignPerformanceDto
    {
        public string Campaign { get; set; } = string.Empty;
        public int Conversions { get; set; }
    }
}
