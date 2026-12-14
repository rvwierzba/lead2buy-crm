using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Goals;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/goals")]
    public class GoalsController : ControllerBase
    {
        private readonly IGoalService _goalService;
        private readonly AppDbContext _db;

        public GoalsController(IGoalService goalService, AppDbContext db)
        {
            _goalService = goalService;
            _db = db;
        }

        // ============================================================
        // GET — META INDIVIDUAL POR USUÁRIO + PERÍODO
        // ============================================================
        [HttpGet("user/{userId:guid}")]
        public async Task<IActionResult> GetUserGoal(Guid userId, [FromQuery] string period)
        {
            var goal = await _goalService.GetUserGoalAsync(userId, period);
            return Ok(goal);
        }

        // ============================================================
        // GET — META DO TIME POR PERÍODO
        // ============================================================
        [HttpGet("team")]
        public async Task<IActionResult> GetTeamGoal([FromQuery] string period)
        {
            var goal = await _goalService.GetTeamGoalAsync(period);
            return Ok(goal);
        }

        // ============================================================
        // GET — LISTAR TODAS AS METAS INDIVIDUAIS (opcionalmente por período)
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpGet("user/list")]
        public async Task<IActionResult> ListUserGoals([FromQuery] string? period)
        {
            var goals = await _goalService.ListUserGoalsAsync(period);
            return Ok(goals);
        }

        // ============================================================
        // GET — LISTAR TODAS AS METAS DO TIME (opcionalmente por período)
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpGet("team/list")]
        public async Task<IActionResult> ListTeamGoals([FromQuery] string? period)
        {
            var goals = await _goalService.ListTeamGoalsAsync(period);
            return Ok(goals);
        }

        // ============================================================
        // GET — BUSCAR META POR ID
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetGoalById(Guid id)
        {
            var goal = await _goalService.GetGoalByIdAsync(id);
            if (goal == null)
                return NotFound();

            return Ok(goal);
        }

        // ============================================================
        // POST — CRIAR OU ATUALIZAR META (já existia)
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpPost("save")]
        public async Task<IActionResult> SaveGoal([FromBody] GoalDto dto)
        {
            var goal = await _goalService.SaveGoalAsync(dto);
            return Ok(goal);
        }

        // ============================================================
        // PUT — ATUALIZAR META POR ID
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateGoal(Guid id, [FromBody] GoalDto dto)
        {
            var updated = await _goalService.UpdateGoalAsync(id, dto);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        // ============================================================
        // DELETE — EXCLUIR META POR ID
        // ============================================================
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteGoal(Guid id)
        {
            var deleted = await _goalService.DeleteGoalAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        // ============================================================
        // ENDPOINTS ANALÍTICOS DE METAS
        // ============================================================
        [Authorize]
        [HttpGet("funnel")]
        public async Task<IActionResult> GetGoalsFunnel([FromQuery] string? period)
        {
            var leads = await _db.Leads.Include(l => l.Opportunity).Include(l => l.ConvertedClient).ToListAsync();
            var total = leads.Count;
            var opportunities = leads.Count(l => l.Status == LeadStatus.Oportunidade || l.Opportunity != null);
            var converted = leads.Count(l => l.Status == LeadStatus.Venda);
            var revenue = leads.Where(l => l.ConvertedClient != null).Sum(l => l.ConvertedClient!.PaidValue);

            return Ok(new
            {
                period = period ?? DateTime.UtcNow.ToString("yyyy-MM"),
                leads = total,
                opportunities,
                converted,
                revenue,
                leadToOppRate = total > 0 ? Math.Round((double)opportunities / total * 100, 1) : 0,
                oppToSaleRate = opportunities > 0 ? Math.Round((double)converted / opportunities * 100, 1) : 0,
                globalConversionRate = total > 0 ? Math.Round((double)converted / total * 100, 1) : 0
            });
        }

        [Authorize]
        [HttpGet("history")]
        public async Task<IActionResult> GetGoalsHistory([FromQuery] string? period)
        {
            var query = _db.Goals.Include(g => g.User).AsQueryable();
            if (!string.IsNullOrWhiteSpace(period))
                query = query.Where(g => g.Period == period);

            var list = await query
                .OrderByDescending(g => g.Period)
                .Select(g => new
                {
                    g.Id,
                    g.Period,
                    Type = g.Type.ToString(),
                    UserName = g.User != null ? g.User.FullName : "Time",
                    g.Leads,
                    g.Opportunities,
                    g.Converted,
                    g.Revenue,
                    g.ConversionRate,
                    g.UpdatedAt
                })
                .ToListAsync();

            return Ok(list);
        }

        [Authorize]
        [HttpGet("ranking")]
        public async Task<IActionResult> GetGoalsRanking([FromQuery] string? period)
        {
            var users = await _db.Users.Where(u => u.IsActive).ToListAsync();
            var leads = await _db.Leads.Include(l => l.ConvertedClient).ToListAsync();

            var ranking = users.Select(u =>
            {
                var uLeads = leads.Where(l => l.ResponsibleUserId == u.Id).ToList();
                var converted = uLeads.Count(l => l.Status == LeadStatus.Venda);
                var revenue = uLeads.Where(l => l.ConvertedClient != null).Sum(l => l.ConvertedClient!.PaidValue);
                return new
                {
                    userId = u.Id,
                    name = u.FullName,
                    leads = uLeads.Count,
                    opportunities = uLeads.Count(l => l.Status == LeadStatus.Oportunidade),
                    converted,
                    revenue,
                    conversionRate = uLeads.Count > 0 ? Math.Round((double)converted / uLeads.Count * 100, 1) : 0
                };
            })
            .OrderByDescending(x => x.revenue)
            .ThenByDescending(x => x.converted)
            .ToList();

            return Ok(ranking);
        }

        [Authorize]
        [HttpGet("origin-performance")]
        public async Task<IActionResult> GetGoalsOriginPerformance([FromQuery] string? period)
        {
            var leads = await _db.Leads.Include(l => l.Source).Include(l => l.ConvertedClient).ToListAsync();
            var origins = leads
                .GroupBy(l => l.Source?.Name ?? "Sem origem")
                .Select(g =>
                {
                    var total = g.Count();
                    var converted = g.Count(l => l.Status == LeadStatus.Venda);
                    var revenue = g.Where(l => l.ConvertedClient != null).Sum(l => l.ConvertedClient!.PaidValue);
                    return new
                    {
                        origin = g.Key,
                        leads = total,
                        converted,
                        revenue,
                        conversionRate = total > 0 ? Math.Round((double)converted / total * 100, 1) : 0
                    };
                })
                .OrderByDescending(x => x.revenue)
                .ToList();

            return Ok(origins);
        }

        [Authorize]
        [HttpGet("insights")]
        public async Task<IActionResult> GetGoalsInsights([FromQuery] string? period)
        {
            var total = await _db.Leads.CountAsync();
            var converted = await _db.Leads.CountAsync(l => l.Status == LeadStatus.Venda);
            var overdue = await _db.Actions.CountAsync(a => a.Status == ActionStatus.Pending && a.ScheduledFor < DateTime.UtcNow.Date);
            var revenue = await _db.ConvertedClients.SumAsync(c => (decimal?)c.PaidValue) ?? 0m;

            return Ok(new
            {
                strengths = new[]
                {
                    $"Receita acumulada de R$ {revenue:N2} com {converted} vendas concluídas.",
                    total > 0 ? $"Taxa de conversão global atual em {Math.Round((double)converted / total * 100, 1)}%." : "Base pronta para captação de novos leads."
                },
                weaknesses = overdue > 0
                    ? new[] { $"{overdue} ação(ões) de follow-up estão atrasadas." }
                    : Array.Empty<string>(),
                opportunities = new[]
                {
                    "Priorizar leads com temperatura Quente (Hot) para acelerar fechamento."
                }
            });
        }

        [Authorize]
        [HttpGet("report")]
        public async Task<IActionResult> GetGoalsReport([FromQuery] string? period)
        {
            var targetPeriod = string.IsNullOrWhiteSpace(period) ? DateTime.UtcNow.ToString("yyyy-MM") : period;
            var teamGoal = await _goalService.GetTeamGoalAsync(targetPeriod);
            var total = await _db.Leads.CountAsync();
            var opportunities = await _db.Leads.CountAsync(l => l.Status == LeadStatus.Oportunidade);
            var converted = await _db.Leads.CountAsync(l => l.Status == LeadStatus.Venda);
            var revenue = await _db.ConvertedClients.SumAsync(c => (decimal?)c.PaidValue) ?? 0m;

            return Ok(new
            {
                period = targetPeriod,
                leads = total,
                opportunities,
                converted,
                revenue,
                conversionRate = total > 0 ? Math.Round((double)converted / total * 100, 1) : 0,
                goal = teamGoal
            });
        }
    }
}
