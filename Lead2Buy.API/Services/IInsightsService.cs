using Lead2Buy.API.DTOs.BI;

namespace Lead2Buy.API.Services
{
    public interface IInsightsService
    {
        Task<AdminReportsOverviewDto> GetOverviewAsync();
        Task<List<ConversionIndicatorsDto>> GetConversionIndicatorsAsync();
        Task<List<TeamPerformanceDto>> GetTeamPerformanceAsync();
        Task<List<UserActivityDto>> GetUserActivityAsync();
    }
}
