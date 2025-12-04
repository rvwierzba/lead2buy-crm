using Lead2Buy.API.DTOs.BI;

namespace Lead2Buy.API.Services
{
    public interface IMetricsService
    {
        Task<List<FunnelSummaryDto>> GetFunnelSummaryAsync();
        Task<List<UserActivityDto>> GetUserActivitiesAsync(int days = 30);
        Task<double> GetConversionRateAsync();
        Task<AdminReportsOverviewDto> GetAdminReportsOverviewAsync();
        Task<IEnumerable<TeamPerformanceDto>> GetTeamPerformanceAsync(string? userName = null);
        Task<ConversionIndicatorsDto> GetConversionIndicatorsAsync();
    }
}
