using Lead2Buy.API.Dtos.Dashboard;
using Lead2Buy.API.DTOs.Dashboard;

namespace Lead2Buy.API.Services;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatisticsAsync();
    Task<List<LeadsOverTimeDto>> GetLeadsOverTimeAsync();
    Task<List<PerformanceBySourceDto>> GetPerformanceBySourceAsync();
    Task<List<RecentContactDto>> GetRecentContactsAsync();
    Task<List<UpcomingTaskDto>> GetUpcomingTasksAsync();

    /// <summary>
    /// Estatísticas administrativas (somente Admin).
    /// </summary>
    Task<object> GetAdminStatisticsAsync();
}
