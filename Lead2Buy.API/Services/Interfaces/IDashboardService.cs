using Lead2Buy.API.DTOs.Dashboard;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardOverviewDto> GetOverviewAsync(DateTime? referenceDate = null);
    }
}
