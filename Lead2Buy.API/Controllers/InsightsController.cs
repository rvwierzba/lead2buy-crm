using Lead2Buy.API.Data;
using Lead2Buy.API.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/insights")]
    [Authorize(Policy = "UserOrAdmin")]
    public class InsightsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public InsightsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview([FromQuery] int days = 30)
        {
            var since = DateTime.UtcNow.AddDays(-days);
            var leads = await _db.Leads
                .Include(l => l.Source)
                .Include(l => l.ConvertedClient)
                .Where(l => l.CreatedAt >= since)
                .ToListAsync();

            var total = leads.Count;
            var opportunities = leads.Count(l => l.Status == LeadStatus.Oportunidade);
            var converted = leads.Count(l => l.Status == LeadStatus.Venda);
            var lost = leads.Count(l => l.Status == LeadStatus.Perdido);
            var revenue = leads.Where(l => l.ConvertedClient != null).Sum(l => l.ConvertedClient!.PaidValue);
            var overdue = await _db.Actions.CountAsync(a => a.Status == ActionStatus.Pending && a.ScheduledFor < DateTime.UtcNow.Date);

            var topSource = leads
                .GroupBy(l => l.Source?.Name ?? "Sem origem")
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? "Sem origem";

            return Ok(new
            {
                days,
                totalLeads = total,
                opportunities,
                converted,
                lost,
                revenue,
                overdueActions = overdue,
                topSource,
                conversionRate = total > 0 ? Math.Round((double)converted / total * 100, 1) : 0,
                recommendations = new[]
                {
                    $"Canal com maior volume nos últimos {days} dias: {topSource}.",
                    overdue > 0 ? $"Existem {overdue} ações atrasadas — priorize os contatos em Follow-Up." : "Nenhuma ação atrasada! Equipe em dia.",
                    opportunities > 0 ? $"Há {opportunities} oportunidades em aberto prontas para envio/fechamento de proposta." : "Gere novas oportunidades qualificando leads novos."
                }
            });
        }
    }
}
