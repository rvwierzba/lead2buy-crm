using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Dashboard;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Lead2Buy.API.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _db;

        public DashboardService(AppDbContext db)
        {
            _db = db;
        }

        // ✅ Estatísticas gerais do funil (baseado em LEADS)
        public async Task<DashboardStatsDto> GetStatisticsAsync()
        {
            var totalLeads = await _db.Leads.CountAsync();

            var propostaStage = await _db.FunnelStages.FirstOrDefaultAsync(s => s.Name == "Proposta Apresentada");
            var negociacaoStage = await _db.FunnelStages.FirstOrDefaultAsync(s => s.Name == "Negociação");
            var convertidoStage = await _db.FunnelStages.FirstOrDefaultAsync(s => s.Name == "Convertido");

            var opportunities = 0;
            if (propostaStage != null || negociacaoStage != null)
            {
                opportunities = await _db.Leads
                    .Where(l =>
                        (propostaStage != null && l.FunnelStageId == propostaStage.Id) ||
                        (negociacaoStage != null && l.FunnelStageId == negociacaoStage.Id))
                    .CountAsync();
            }

            var convertedLeads = 0;
            if (convertidoStage != null)
            {
                convertedLeads = await _db.Leads
                    .Where(l => l.FunnelStageId == convertidoStage.Id)
                    .CountAsync();
            }

            var newLeadsThisMonth = await _db.Leads
                .Where(l => l.CreatedAt.Month == DateTime.UtcNow.Month &&
                            l.CreatedAt.Year == DateTime.UtcNow.Year)
                .CountAsync();

            var pendingTasks = await _db.CrmTasks
                .Where(t => !t.IsCompleted && t.DueDate.Date <= DateTime.UtcNow.Date)
                .CountAsync();

            double conversionRate = opportunities > 0
                ? (double)convertedLeads / opportunities * 100
                : 0;

            return new DashboardStatsDto
            {
                TotalLeads = totalLeads,
                Opportunities = opportunities,
                ConvertedLeads = convertedLeads,
                ConversionRate = Math.Round(conversionRate, 2),
                PendingTasks = pendingTasks,
                NewLeadsThisMonth = newLeadsThisMonth
            };
        }

        // ✅ Leads criados ao longo do tempo (últimos 6 meses)
        public async Task<List<LeadsOverTimeDto>> GetLeadsOverTimeAsync()
        {
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);

            var leads = await _db.Leads
                .Where(l => l.CreatedAt >= sixMonthsAgo)
                .GroupBy(l => new { l.CreatedAt.Year, l.CreatedAt.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToListAsync();

            return leads.Select(l => new LeadsOverTimeDto
            {
                Date = new DateTime(l.Year, l.Month, 1).ToString("MMM/yy", CultureInfo.InvariantCulture),
                Count = l.Count
            }).ToList();
        }

        // ✅ Performance por origem (baseado em LEADS)
        public async Task<List<PerformanceBySourceDto>> GetPerformanceBySourceAsync()
        {
            return await _db.Leads
                .Where(l => !string.IsNullOrEmpty(l.Source))
                .GroupBy(l => l.Source)
                .Select(g => new PerformanceBySourceDto
                {
                    Source = g.Key ?? "Desconhecida",
                    Count = g.Count()
                })
                .OrderByDescending(p => p.Count)
                .ToListAsync();
        }

        // ✅ LEADS recentes
        public async Task<List<RecentLeadDto>> GetRecentLeadsAsync()
        {
            return await _db.Leads
                .OrderByDescending(l => l.CreatedAt)
                .Take(5)
                .Select(l => new RecentLeadDto
                {
                    Id = l.Id,
                    Name = l.Name,
                    Email = l.Email ?? "",
                    CreatedAt = l.CreatedAt,
                    Source = l.Source ?? ""
                })
                .ToListAsync();
        }

        // ✅ Próximas tarefas (baseado em LEADS)
        public async Task<List<UpcomingTaskDto>> GetUpcomingTasksAsync()
        {
            return await _db.CrmTasks
                .Include(t => t.Lead)
                .Where(t => !t.IsCompleted)
                .OrderBy(t => t.DueDate)
                .Take(5)
                .Select(t => new UpcomingTaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    DueDate = t.DueDate,
                    LeadName = t.Lead != null ? t.Lead.Name : "Sem lead"
                })
                .ToListAsync();
        }

        // ✅ Estatísticas administrativas
        public async Task<object> GetAdminStatisticsAsync()
        {
            var activeUsers = await _db.Users.CountAsync();

            return new
            {
                activeUsers,
                reportsGenerated = 0
            };
        }
    }
}
