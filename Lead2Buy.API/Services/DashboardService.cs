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

        public async Task<DashboardStatsDto> GetStatisticsAsync()
        {
            var totalLeads = await _db.Contacts.CountAsync();

            var propostaStage = await _db.FunnelStages.FirstOrDefaultAsync(s => s.Name == "Proposta Apresentada");
            var negociacaoStage = await _db.FunnelStages.FirstOrDefaultAsync(s => s.Name == "Negociação");
            var convertidoStage = await _db.FunnelStages.FirstOrDefaultAsync(s => s.Name == "Convertido");

            var opportunities = 0;
            if (propostaStage != null || negociacaoStage != null)
            {
                opportunities = await _db.Contacts
                    .Where(c =>
                        (propostaStage != null && c.FunnelStageId == propostaStage.Id) ||
                        (negociacaoStage != null && c.FunnelStageId == negociacaoStage.Id))
                    .CountAsync();
            }

            var convertedLeads = 0;
            if (convertidoStage != null)
            {
                convertedLeads = await _db.Contacts
                    .Where(c => c.FunnelStageId == convertidoStage.Id)
                    .CountAsync();
            }

            var newContactsThisMonth = await _db.Contacts
                .Where(c => c.CreatedAt.Month == DateTime.UtcNow.Month && c.CreatedAt.Year == DateTime.UtcNow.Year)
                .CountAsync();

            var pendingTasks = await _db.CrmTasks
                .Where(t => !t.IsCompleted && t.DueDate.Date <= DateTime.UtcNow.Date)
                .CountAsync();

            double conversionRate = opportunities > 0 ? (double)convertedLeads / opportunities * 100 : 0;

            return new DashboardStatsDto
            {
                TotalLeads = totalLeads,
                Opportunities = opportunities,
                ConvertedLeads = convertedLeads,
                ConversionRate = Math.Round(conversionRate, 2),
                PendingTasks = pendingTasks,
                NewContactsThisMonth = newContactsThisMonth
            };
        }

        public async Task<List<LeadsOverTimeDto>> GetLeadsOverTimeAsync()
        {
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            var leads = await _db.Contacts
                .Where(c => c.CreatedAt >= sixMonthsAgo)
                .GroupBy(c => new { c.CreatedAt.Year, c.CreatedAt.Month })
                .Select(g => new { Month = g.Key.Month, Year = g.Key.Year, Count = g.Count() })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToListAsync();

            return leads.Select(l => new LeadsOverTimeDto
            {
                Date = new DateTime(l.Year, l.Month, 1).ToString("MMM/yy", CultureInfo.InvariantCulture),
                Count = l.Count
            }).ToList();
        }

        public async Task<List<PerformanceBySourceDto>> GetPerformanceBySourceAsync()
        {
            return await _db.Contacts
                .Where(c => !string.IsNullOrEmpty(c.Source))
                .GroupBy(c => c.Source)
                .Select(g => new PerformanceBySourceDto { Source = g.Key ?? "Desconhecida", Count = g.Count() })
                .OrderByDescending(p => p.Count)
                .ToListAsync();
        }

        public async Task<List<RecentContactDto>> GetRecentContactsAsync()
        {
            return await _db.Contacts
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .Select(c => new RecentContactDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email ?? "",
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<List<UpcomingTaskDto>> GetUpcomingTasksAsync()
        {
            return await _db.CrmTasks
                .Include(t => t.Contact)
                .Where(t => !t.IsCompleted)
                .OrderBy(t => t.DueDate)
                .Take(5)
                .Select(t => new UpcomingTaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    DueDate = t.DueDate,
                    ContactName = t.Contact != null ? t.Contact.Name : "Sem contato"
                })
                .ToListAsync();
        }

        /// <summary>
        /// Estatísticas administrativas (somente Admin).
        /// </summary>
        public async Task<object> GetAdminStatisticsAsync()
        {
            // Se não existe relação User -> Tasks, vamos considerar "ativos" os usuários que têm pelo menos 1 contato ou tarefa atribuída
            var activeUsers = await _db.Users.CountAsync();

            return new
            {
                activeUsers,
                reportsGenerated = 0 // placeholder
            };
        }
    }
}
