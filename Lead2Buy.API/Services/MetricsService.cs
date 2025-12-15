using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.BI;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services
{
    public class MetricsService : IMetricsService
    {
        private readonly AppDbContext _db;

        public MetricsService(AppDbContext db)
        {
            _db = db;
        }

        // ✅ Resumo do funil baseado em LEADS
        public async Task<List<FunnelSummaryDto>> GetFunnelSummaryAsync()
        {
            var summary = await _db.Leads
                .GroupBy(l => l.FunnelStageId)
                .Select(g => new FunnelSummaryDto
                {
                    StageId = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return summary;
        }

        // ✅ Atividades de usuários (continua igual)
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

        // ✅ Taxa de conversão baseada em LEADS
        public async Task<double> GetConversionRateAsync()
        {
            var total = await _db.Leads.CountAsync();
            if (total == 0) return 0;

            var lastStage = await _db.FunnelStages
                .OrderByDescending(f => f.Order)
                .FirstOrDefaultAsync();

            if (lastStage == null) return 0;

            var converted = await _db.Leads
                .CountAsync(l => l.FunnelStageId == lastStage.Id);

            return (double)converted / total * 100;
        }

        // ✅ Relatório geral
        public async Task<AdminReportsOverviewDto> GetAdminReportsOverviewAsync()
        {
            var totalUsers = await _db.Users.CountAsync();
            var activeUsers = await _db.Users.CountAsync(u => u.Tasks.Any());

            var totalLeads = await _db.Leads.CountAsync();
            var conversions = await GetConversionRateAsync();

            return new AdminReportsOverviewDto
            {
                UsersReport = new UsersReportDto { Total = totalUsers, Active = activeUsers },
                SystemReport = new SystemReportDto { UptimePercent = 99.95, ErrorsLast24h = 0 },
                PerformanceReport = new PerformanceReportDto { TotalLeads = totalLeads, Conversions = conversions }
            };
        }

        // ✅ Performance da equipe baseada em LEADS
        public async Task<IEnumerable<TeamPerformanceDto>> GetTeamPerformanceAsync(string? userName = null)
        {
            var query = _db.Leads.Include(l => l.ResponsibleUser).AsQueryable();

            if (!string.IsNullOrWhiteSpace(userName))
                query = query.Where(l => l.ResponsibleUser != null && l.ResponsibleUser.Name == userName);

            var performance = await query
                .GroupBy(l => l.ResponsibleUser!.Name)
                .Select(g => new TeamPerformanceDto
                {
                    UserName = g.Key ?? "Sem responsável",
                    LeadsHandled = g.Count(),
                    CompletedTasks = g.Sum(l => l.Tasks.Count(t => t.IsCompleted))
                })
                .ToListAsync();

            return performance;
        }

        // ✅ Indicadores de conversão baseados em LEADS
        public async Task<ConversionIndicatorsDto> GetConversionIndicatorsAsync()
        {
            var total = await _db.Leads.CountAsync();
            if (total == 0)
                return new ConversionIndicatorsDto { ConversionRate = 0, AverageConversionTimeDays = 0, LossRate = 0 };

            var lastStage = await _db.FunnelStages.OrderByDescending(f => f.Order).FirstOrDefaultAsync();
            if (lastStage == null)
                return new ConversionIndicatorsDto { ConversionRate = 0, AverageConversionTimeDays = 0, LossRate = 0 };

            var converted = await _db.Leads.CountAsync(l => l.FunnelStageId == lastStage.Id);

            var lost = await _db.Leads.CountAsync(l => l.Observations != null && l.Observations.Contains("Lost"));

            var tempoMedio = 18; // mock

            return new ConversionIndicatorsDto
            {
                ConversionRate = (double)converted / total * 100,
                AverageConversionTimeDays = tempoMedio,
                LossRate = (double)lost / total * 100
            };
        }
    }
}
