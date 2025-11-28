using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.BI;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services;

public class MetricsService : IMetricsService
{
    private readonly AppDbContext _db;

    public MetricsService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<FunnelSummaryDto>> GetFunnelSummaryAsync()
    {
        var summary = await _db.Contacts
            .GroupBy(c => c.FunnelStageId)
            .Select(g => new FunnelSummaryDto
            {
                StageId = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        return summary;
    }

    public async Task<List<UserActivityDto>> GetUserActivitiesAsync(int days = 30)
    {
        var since = DateTime.UtcNow.AddDays(-days);

        var activities = await _db.UserActivities
            .Where(a => a.OccurredAt >= since)
            .GroupBy(a => new { a.UserId, a.ActionType })
            .Select(g => new UserActivityDto
            {
                UserId = g.Key.UserId,
                ActionType = g.Key.ActionType,
                Count = g.Count()
            })
            .ToListAsync();

        return activities;
    }

    public async Task<double> GetConversionRateAsync()
    {
        var total = await _db.Contacts.CountAsync();
        if (total == 0) return 0;

        var lastStage = await _db.FunnelStages
            .OrderByDescending(f => f.Order)
            .FirstOrDefaultAsync();

        if (lastStage == null) return 0;

        var converted = await _db.Contacts
            .CountAsync(c => c.FunnelStageId == lastStage.Id);

        return (double)converted / total * 100;
    }

    public async Task<AdminReportsOverviewDto> GetAdminReportsOverviewAsync()
    {
        var totalUsers = await _db.Users.CountAsync();
        var activeUsers = await _db.Users.CountAsync(u => u.Tasks.Any());

        var totalLeads = await _db.Contacts.CountAsync();
        var conversions = await GetConversionRateAsync();

        return new AdminReportsOverviewDto
        {
            UsersReport = new UsersReportDto { Total = totalUsers, Active = activeUsers },
            SystemReport = new SystemReportDto { UptimePercent = 99.95, ErrorsLast24h = 0 }, // mock
            PerformanceReport = new PerformanceReportDto { TotalLeads = totalLeads, Conversions = conversions }
        };
    }

    public async Task<IEnumerable<TeamPerformanceDto>> GetTeamPerformanceAsync(string? team = null)
    {
        var query = _db.Contacts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(team))
            query = query.Where(c => c.Team == team);

        var performance = await query
            .GroupBy(c => c.Team)
            .Select(g => new TeamPerformanceDto
            {
                Team = g.Key ?? "Sem equipe",
                Count = g.Count()
            })
            .ToListAsync();

        return performance;
    }

    public async Task<IEnumerable<CampaignPerformanceDto>> GetCampaignPerformanceAsync()
    {
        var performance = await _db.Contacts
            .GroupBy(c => c.Campaign)
            .Select(g => new CampaignPerformanceDto
            {
                Campaign = g.Key ?? "Sem campanha",
                Conversions = g.Count(c => c.FunnelStageId == _db.FunnelStages.Max(f => f.Order))
            })
            .ToListAsync();

        return performance;
    }

    public async Task<ConversionIndicatorsDto> GetConversionIndicatorsAsync()
    {
        var total = await _db.Contacts.CountAsync();
        if (total == 0)
            return new ConversionIndicatorsDto { ConversionRate = 0, AverageConversionTimeDays = 0, LossRate = 0 };

        var lastStage = await _db.FunnelStages.OrderByDescending(f => f.Order).FirstOrDefaultAsync();
        if (lastStage == null)
            return new ConversionIndicatorsDto { ConversionRate = 0, AverageConversionTimeDays = 0, LossRate = 0 };

        var converted = await _db.Contacts.CountAsync(c => c.FunnelStageId == lastStage.Id);
        var lost = await _db.Contacts.CountAsync(c => c.IsLost);

        // mock: tempo médio de conversão
        var tempoMedio = 18;

        return new ConversionIndicatorsDto
        {
            ConversionRate = (double)converted / total * 100,
            AverageConversionTimeDays = tempoMedio,
            LossRate = (double)lost / total * 100
        };
    }
}
