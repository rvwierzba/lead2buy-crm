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

            var totalContacts = await _db.Contacts.CountAsync();
            var conversions = await GetConversionRateAsync();

            return new AdminReportsOverviewDto
            {
                UsersReport = new UsersReportDto { Total = totalUsers, Active = activeUsers },
                SystemReport = new SystemReportDto { UptimePercent = 99.95, ErrorsLast24h = 0 }, // mock
                PerformanceReport = new PerformanceReportDto { TotalLeads = totalContacts, Conversions = conversions }
            };
        }

        // Performance da equipe usando ResponsibleUser.Name
        public async Task<IEnumerable<TeamPerformanceDto>> GetTeamPerformanceAsync(string? userName = null)
        {
            var query = _db.Contacts.Include(c => c.ResponsibleUser).AsQueryable();

            if (!string.IsNullOrWhiteSpace(userName))
                query = query.Where(c => c.ResponsibleUser != null && c.ResponsibleUser.Name == userName);

            var performance = await query
                .GroupBy(c => c.ResponsibleUser!.Name)
                .Select(g => new TeamPerformanceDto
                {
                    UserName = g.Key ?? "Sem responsável",
                    LeadsHandled = g.Count(),
                    CompletedTasks = g.Sum(c => c.Tasks.Count(t => t.IsCompleted))
                })
                .ToListAsync();

            return performance;
        }

        // Performance por campanha removido, pois Contact não tem CampaignId
        // Se quiser, podemos agrupar por Source ou Interest

        public async Task<ConversionIndicatorsDto> GetConversionIndicatorsAsync()
        {
            var total = await _db.Contacts.CountAsync();
            if (total == 0)
                return new ConversionIndicatorsDto { ConversionRate = 0, AverageConversionTimeDays = 0, LossRate = 0 };

            var lastStage = await _db.FunnelStages.OrderByDescending(f => f.Order).FirstOrDefaultAsync();
            if (lastStage == null)
                return new ConversionIndicatorsDto { ConversionRate = 0, AverageConversionTimeDays = 0, LossRate = 0 };

            var converted = await _db.Contacts.CountAsync(c => c.FunnelStageId == lastStage.Id);

            // Não existe IsLost → podemos usar Interest ou Observations para marcar perdidos
            var lost = await _db.Contacts.CountAsync(c => c.Observations != null && c.Observations.Contains("Lost"));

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
}
