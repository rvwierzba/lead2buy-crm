// Services/IInsightsService.cs
using Lead2Buy.API.DTOs.BI;

namespace Lead2Buy.API.Services;

public interface IInsightsService
{
    Task<List<InsightDto>> GetOverviewAsync(int days = 30);
}
