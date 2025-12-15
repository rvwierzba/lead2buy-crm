using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.BI;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services
{
    public class InsightsService : IInsightsService
    {
        private readonly AppDbContext _db;

        public InsightsService(AppDbContext db)
        {
            _db = db;
        }

        // ✅ Visão geral: total de LEADS e tarefas
        public async Task<AdminReportsOverviewDto> GetOverviewAsync()
        {
            var totalLeads = await _db.Leads.CountAsync();
            var totalTasks = await _db.CrmTasks.CountAsync();
            var completedTasks = await _db.CrmTasks.CountAsync(t => t.IsCompleted);
            var completionRate = totalTasks == 0 ? 0.0 : (double)completedTasks / totalTasks;

            return new AdminReportsOverviewDto
            {
                TotalLeads = totalLeads,
                TotalTasks = totalTasks,
                CompletedTasks = completedTasks,
                CompletionRate = completionRate
            };
        }

        // ✅ Indicadores de conversão por estágio (baseado em LEADS)
        public async Task<List<ConversionIndicatorsDto>> GetConversionIndicatorsAsync()
        {
            var query = await _db.Leads
                .Include(l => l.FunnelStage)
                .GroupBy(l => l.FunnelStage!.Name)
                .Select(g => new ConversionIndicatorsDto
                {
                    Stage = g.Key ?? "Unknown",
                    Count = g.Count()
                })
                .ToListAsync();

            return query;
        }

        // ✅ Performance da equipe (baseado em LEADS)
        public async Task<List<TeamPerformanceDto>> GetTeamPerformanceAsync()
        {
            var grouped = await _db.Leads
                .Include(l => l.ResponsibleUser)
                .Where(l => l.ResponsibleUserId != null)
                .GroupBy(l => l.ResponsibleUser!.Name)
                .Select(g => new TeamPerformanceDto
                {
                    UserName = g.Key ?? "Unknown",
                    LeadsHandled = g.Count(),
                    CompletedTasks = g.Sum(l => l.Tasks.Count(t => t.IsCompleted))
                })
                .ToListAsync();

            return grouped;
        }

        // ✅ Atividade de usuário (continua igual)
        public async Task<List<UserActivityDto>> GetUserActivityAsync()
        {
            var createdCount = await _db.CrmTasks.CountAsync();
            var completedCount = await _db.CrmTasks.Where(t => t.IsCompleted).CountAsync();

            return new List<UserActivityDto>
            {
                new UserActivityDto
                {
                    TasksCreated = createdCount,
                    TasksCompleted = completedCount
                }
            };
        }
    }
}
