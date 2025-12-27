namespace Lead2Buy.API.DTOs.Reports
{
    public class FunnelCompareDto
    {
        public FunnelSummaryDto Current { get; set; } = new();
        public FunnelSummaryDto Previous { get; set; } = new();
    }
}
