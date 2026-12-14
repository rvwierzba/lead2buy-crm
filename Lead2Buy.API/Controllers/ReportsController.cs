using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Reports;
using Lead2Buy.API.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lead2Buy.API.Domain;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("sales-by-city")]
        public async Task<ActionResult<IEnumerable<SalesByCityDto>>> GetSalesByCity(
            [FromQuery] DateTime? start,
            [FromQuery] DateTime? end)
        {
            var query = _context.Leads
                .Include(l => l.Address)
                .Include(l => l.ConvertedClient)
                .Where(l => l.Status == LeadStatus.Venda);

            if (start.HasValue)
                query = query.Where(l => l.ConvertedClient!.ClosedAt >= start.Value);

            if (end.HasValue)
                query = query.Where(l => l.ConvertedClient!.ClosedAt <= end.Value);

            var result = await query
                .Where(l => l.Address != null)
                .GroupBy(l => new { l.Address!.City, l.Address.State })
                .Select(g => new SalesByCityDto
                {
                    City = g.Key.City!,
                    State = g.Key.State!,
                    Sales = g.Count(),
                    Revenue = g.Sum(x => x.ConvertedClient!.PaidValue)
                })
                .OrderByDescending(x => x.Sales)
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("funnel")]
        public async Task<ActionResult<object>> GetFunnel(
            [FromQuery] DateTime? start,
            [FromQuery] DateTime? end)
        {
            var leads = _context.Leads
                .Include(l => l.Opportunity)
                .Include(l => l.ConvertedClient)
                .AsQueryable();

            if (start.HasValue)
                leads = leads.Where(l => l.CreatedAt >= start.Value);

            if (end.HasValue)
                leads = leads.Where(l => l.CreatedAt <= end.Value);

            var totalLeads = await leads.CountAsync();

            var opportunities = await leads
                .Where(l => l.Opportunity != null)
                .CountAsync();

            var converted = await leads
                .Where(l => l.Status == LeadStatus.Venda)
                .CountAsync();

            var revenue = await leads
                .Where(l => l.ConvertedClient != null)
                .SumAsync(l => (decimal?)l.ConvertedClient!.PaidValue) ?? 0;

            var potentialRevenue = await leads
                .Where(l => l.Opportunity != null)
                .SumAsync(l => (decimal?)l.Opportunity!.TicketValue) ?? 0;

            var ticket = converted > 0 ? revenue / converted : 0;

            return Ok(new
            {
                totalLeads,
                opportunities,
                converted,
                efficiencyLeadToOpp = totalLeads > 0 ? (double)opportunities / totalLeads * 100 : 0,
                efficiencyOppToSale = opportunities > 0 ? (double)converted / opportunities * 100 : 0,
                efficiencyGlobal = totalLeads > 0 ? (double)converted / totalLeads * 100 : 0,
                potentialRevenue,
                revenue,
                ticket
            });
        }

        [HttpGet("performance-by-source")]
        public async Task<ActionResult<IEnumerable<object>>> GetPerformanceBySource(
            [FromQuery] DateTime? start,
            [FromQuery] DateTime? end)
        {
            var leads = _context.Leads
                .Include(l => l.Source)
                .Include(l => l.ConvertedClient)
                .AsQueryable();

            if (start.HasValue)
                leads = leads.Where(l => l.CreatedAt >= start.Value);

            if (end.HasValue)
                leads = leads.Where(l => l.CreatedAt <= end.Value);

            var grouped = await leads
                .GroupBy(l => l.Source!.Name)
                .Select(g => new
                {
                    source = g.Key,
                    leads = g.Count(),
                    converted = g.Count(x => x.Status == LeadStatus.Venda),
                    revenue = g.Where(x => x.ConvertedClient != null)
                               .Sum(x => (decimal?)x.ConvertedClient!.PaidValue) ?? 0
                })
                .ToListAsync();

            var avg = grouped.Average(x => x.converted);

            var result = grouped.Select(g =>
            {
                double conversionRate = g.leads > 0
                    ? (double)g.converted / g.leads * 100
                    : 0;

                string status =
                    g.converted > avg * 1.2 ? "bom" :
                    g.converted < avg * 0.8 ? "ruim" :
                    "neutro";

                return new
                {
                    g.source,
                    g.leads,
                    g.converted,
                    conversionRate,
                    g.revenue,
                    variation = 0,
                    status
                };
            })
            .OrderByDescending(x => x.converted)
            .ToList();

            return Ok(result);
        }

        [HttpGet("performance-by-user")]
        public async Task<ActionResult<IEnumerable<object>>> GetPerformanceByUser(
            [FromQuery] DateTime? start,
            [FromQuery] DateTime? end)
        {
            var leads = _context.Leads
                .Include(l => l.ResponsibleUser)
                .Include(l => l.Opportunity)
                .Include(l => l.ConvertedClient)
                .AsQueryable();

            if (start.HasValue)
                leads = leads.Where(l => l.CreatedAt >= start.Value);

            if (end.HasValue)
                leads = leads.Where(l => l.CreatedAt <= end.Value);

            var grouped = await leads
                .Where(l => l.ResponsibleUser != null)
                .GroupBy(l => l.ResponsibleUser!.FullName)
                .Select(g => new
                {
                    user = g.Key,
                    leads = g.Count(),
                    opportunities = g.Count(x => x.Opportunity != null),
                    converted = g.Count(x => x.Status == LeadStatus.Venda),
                    revenue = g.Where(x => x.ConvertedClient != null)
                               .Sum(x => (decimal?)x.ConvertedClient!.PaidValue) ?? 0
                })
                .ToListAsync();

            var avg = grouped.Average(x => x.converted);

            var result = grouped.Select(g =>
            {
                double conversionRate = g.leads > 0
                    ? (double)g.converted / g.leads * 100
                    : 0;

                int score = (int)(g.revenue / 1000m + (decimal)conversionRate * 2m);


                string status =
                    g.converted > avg * 1.2 ? "bom" :
                    g.converted < avg * 0.8 ? "ruim" :
                    "neutro";

                return new
                {
                    g.user,
                    g.leads,
                    g.opportunities,
                    g.converted,
                    g.revenue,
                    conversionRate,
                    score,
                    status
                };
            })
            .OrderByDescending(x => x.score)
            .ToList();

            return Ok(result);
        }

        [HttpGet("insights")]
        public async Task<ActionResult<object>> GetInsights(
            [FromQuery] DateTime? start,
            [FromQuery] DateTime? end)
        {
            var leads = _context.Leads
                .Include(l => l.Source)
                .Include(l => l.ResponsibleUser)
                .Include(l => l.Opportunity)
                .Include(l => l.ConvertedClient)
                .Include(l => l.Interactions)
                .AsQueryable();

            if (start.HasValue)
                leads = leads.Where(l => l.CreatedAt >= start.Value);

            if (end.HasValue)
                leads = leads.Where(l => l.CreatedAt <= end.Value);

            var list = await leads.ToListAsync();

            int totalLeads = list.Count;
            int opportunities = list.Count(l => l.Opportunity != null);
            int converted = list.Count(l => l.Status == LeadStatus.Venda);

            double convLeadToOpp = totalLeads > 0 ? (double)opportunities / totalLeads * 100 : 0;
            double convOppToSale = opportunities > 0 ? (double)converted / opportunities * 100 : 0;

            var responseTimes = list
                .Where(l => l.Interactions.Any())
                .Select(l => (l.Interactions.Min(i => i.CreatedAt) - l.CreatedAt).TotalMinutes)
                .ToList();

            double avgResponse = responseTimes.Any() ? responseTimes.Average() : 0;

            var convBySource = list
                .Where(l => l.Source != null)
                .GroupBy(l => l.Source!.Name)
                .Select(g => new
                {
                    Source = g.Key,
                    Conversion = g.Count(x => x.Status == LeadStatus.Venda) * 100.0 / g.Count()
                })
                .ToList();

            var lowSources = convBySource.Where(x => x.Conversion < 5).Select(x => x.Source).ToList();
            var highSources = convBySource.Where(x => x.Conversion > 20).Select(x => x.Source).ToList();

            var lostByDay = list
                .Where(l => l.Status != LeadStatus.Venda)
                .GroupBy(l => l.CreatedAt.DayOfWeek)
                .Select(g => new { Day = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            var anomalyDay = lostByDay.FirstOrDefault()?.Day.ToString();

            var gargalos = new List<string>();

            if (avgResponse > 240)
                gargalos.Add("Tempo de resposta inicial muito alto (>4 horas)");

            if (convLeadToOpp < 20)
                gargalos.Add("Baixa taxa de qualificação de leads");

            if (convOppToSale < 30)
                gargalos.Add("Baixa taxa de fechamento de oportunidades");

            if (lowSources.Any())
                gargalos.Add($"Fontes com conversão muito baixa: {string.Join(", ", lowSources)}");

            var strengths = new List<string>();

            if (highSources.Any())
                strengths.Add($"Fontes com alta conversão: {string.Join(", ", highSources)}");

            if (convOppToSale > 50)
                strengths.Add("Ótima taxa de fechamento de oportunidades");

            if (avgResponse < 60)
                strengths.Add("Tempo de resposta excelente (<1 hora)");

            var anomalies = new List<string>();

            if (anomalyDay != null)
                anomalies.Add($"Pico de leads perdidos às {anomalyDay}s");

            var recommendations = new List<string>();

            if (avgResponse > 240)
                recommendations.Add("Implementar follow-up automático para reduzir tempo de resposta");

            if (lowSources.Any())
                recommendations.Add("Rever investimento em fontes com baixa conversão");

            if (convLeadToOpp < 20)
                recommendations.Add("Melhorar processo de qualificação inicial");

            if (convOppToSale < 30)
                recommendations.Add("Treinar equipe para fechamento de oportunidades");

            return Ok(new
            {
                gargalos,
                strengths,
                anomalies,
                recommendations
            });
        }

        [HttpGet("map")]
        public async Task<ActionResult<object>> GetGeoMap(
            [FromQuery] DateTime? start,
            [FromQuery] DateTime? end)
        {
            var leads = _context.Leads
                .Include(l => l.Address)
                .Include(l => l.ConvertedClient)
                .AsQueryable();

            if (start.HasValue)
                leads = leads.Where(l => l.CreatedAt >= start.Value);

            if (end.HasValue)
                leads = leads.Where(l => l.CreatedAt <= end.Value);

            var list = await leads
                .Where(l => l.Status == LeadStatus.Venda && l.Address != null)
                .ToListAsync();

            var states = list
                .GroupBy(l => l.Address!.State)
                .Select(g => new
                {
                    state = g.Key,
                    sales = g.Count(),
                    revenue = g.Sum(x => x.ConvertedClient!.PaidValue)
                })
                .OrderByDescending(x => x.sales)
                .ToList();

            var cities = list
                .GroupBy(l => new { l.Address!.City, l.Address.State })
                .Select(g => new
                {
                    city = g.Key.City,
                    state = g.Key.State,
                    sales = g.Count(),
                    revenue = g.Sum(x => x.ConvertedClient!.PaidValue)
                })
                .OrderByDescending(x => x.sales)
                .ToList();

            var totalStates = states.Count;
            var totalCities = cities.Count;
            var totalSales = list.Count;
            var totalRevenue = list.Sum(x => x.ConvertedClient!.PaidValue);

            return Ok(new
            {
                totals = new
                {
                    totalStates,
                    totalCities,
                    totalSales,
                    totalRevenue
                },
                states,
                cities
            });
        }

        [HttpGet("timeline")]
        public async Task<ActionResult<IEnumerable<object>>> GetTimeline(
            [FromQuery] DateTime? start,
            [FromQuery] DateTime? end)
        {
            var leads = _context.Leads
                .Include(l => l.ConvertedClient)
                .AsQueryable();

            if (start.HasValue)
                leads = leads.Where(l => l.CreatedAt >= start.Value);

            if (end.HasValue)
                leads = leads.Where(l => l.CreatedAt <= end.Value);

            var list = await leads.ToListAsync();

            var timeline = list
                .GroupBy(l => l.CreatedAt.Date)
                .Select(g => new
                {
                    date = g.Key,
                    leads = g.Count(),
                    sales = g.Count(x => x.Status == LeadStatus.Venda)
                })
                .OrderBy(x => x.date)
                .ToList();

            return Ok(timeline);
        }

        [HttpGet("funnel/compare")]
        public async Task<ActionResult<FunnelCompareDto>> GetFunnelCompare(
            [FromQuery] DateTime? start,
            [FromQuery] DateTime? end,
            [FromQuery] Guid? responsibleId,
            [FromQuery] Guid? sourceId)
        {
            var endCurrent = end ?? DateTime.UtcNow.Date;
            var startCurrent = start ?? endCurrent.AddDays(-30);

            var range = endCurrent - startCurrent;
            var endPrevious = startCurrent;
            var startPrevious = startCurrent - range;

            var baseQuery = _context.Leads
                .Include(l => l.Opportunity)
                .Include(l => l.ConvertedClient)
                .AsQueryable();

            if (responsibleId.HasValue)
                baseQuery = baseQuery.Where(l => l.ResponsibleUserId == responsibleId.Value);

            if (sourceId.HasValue)
                baseQuery = baseQuery.Where(l => l.SourceId == sourceId.Value);

            var current = await BuildFunnelSummaryAsync(baseQuery, startCurrent, endCurrent);
            var previous = await BuildFunnelSummaryAsync(baseQuery, startPrevious, endPrevious);

            var result = new FunnelCompareDto
            {
                Current = current,
                Previous = previous
            };

            return Ok(result);
        }

        private async Task<FunnelSummaryDto> BuildFunnelSummaryAsync(
            IQueryable<Lead> baseQuery,
            DateTime start,
            DateTime end)
        {
            var leads = baseQuery
                .Where(l => l.CreatedAt >= start && l.CreatedAt <= end);

            var totalLeads = await leads.CountAsync();

            var opportunities = await leads
                .Where(l => l.Opportunity != null)
                .CountAsync();

            var converted = await leads
                .Where(l => l.Status == LeadStatus.Venda)
                .CountAsync();

            var revenue = await leads
                .Where(l => l.ConvertedClient != null)
                .SumAsync(l => (decimal?)l.ConvertedClient!.PaidValue) ?? 0;

            var potentialRevenue = await leads
                .Where(l => l.Opportunity != null)
                .SumAsync(l => (decimal?)l.Opportunity!.TicketValue) ?? 0;

            var ticket = converted > 0 ? revenue / converted : 0;

            return new FunnelSummaryDto
            {
                TotalLeads = totalLeads,
                Opportunities = opportunities,
                Converted = converted,
                EfficiencyLeadToOpp = totalLeads > 0 ? (double)opportunities / totalLeads * 100 : 0,
                EfficiencyOppToSale = opportunities > 0 ? (double)converted / opportunities * 100 : 0,
                EfficiencyGlobal = totalLeads > 0 ? (double)converted / totalLeads * 100 : 0,
                PotentialRevenue = potentialRevenue,
                Revenue = revenue,
                Ticket = ticket
            };
        }

        [HttpGet("admin")]
        public async Task<IActionResult> GetAdminReport()
        {
            var totalUsers = await _context.Users.CountAsync(u => u.IsActive);
            var totalLeads = await _context.Leads.CountAsync();
            var totalConverted = await _context.Leads.CountAsync(l => l.Status == LeadStatus.Venda);
            var totalRevenue = await _context.ConvertedClients.SumAsync(c => (decimal?)c.PaidValue) ?? 0m;

            return Ok(new
            {
                totalUsers,
                totalLeads,
                totalConverted,
                totalRevenue,
                conversionRate = totalLeads > 0 ? Math.Round((double)totalConverted / totalLeads * 100, 1) : 0
            });
        }

        [HttpGet("team-performance")]
        public async Task<IActionResult> GetTeamPerformance([FromQuery] string? team)
        {
            var users = await _context.Users.Where(u => u.IsActive).ToListAsync();
            var leads = await _context.Leads.Include(l => l.ConvertedClient).ToListAsync();

            var result = users.Select(u =>
            {
                var uLeads = leads.Where(l => l.ResponsibleUserId == u.Id).ToList();
                var converted = uLeads.Count(l => l.Status == LeadStatus.Venda);
                var revenue = uLeads.Where(l => l.ConvertedClient != null).Sum(l => l.ConvertedClient!.PaidValue);
                return new
                {
                    userId = u.Id,
                    userName = u.FullName,
                    leads = uLeads.Count,
                    converted,
                    revenue,
                    conversionRate = uLeads.Count > 0 ? Math.Round((double)converted / uLeads.Count * 100, 1) : 0
                };
            });

            return Ok(result);
        }

        [HttpGet("campaign-performance")]
        public async Task<IActionResult> GetCampaignPerformance()
        {
            var leads = await _context.Leads.Include(l => l.Source).Include(l => l.ConvertedClient).ToListAsync();
            var result = leads
                .GroupBy(l => l.Source?.Name ?? "Sem origem")
                .Select(g => new
                {
                    campaign = g.Key,
                    leads = g.Count(),
                    converted = g.Count(l => l.Status == LeadStatus.Venda),
                    revenue = g.Where(l => l.ConvertedClient != null).Sum(l => l.ConvertedClient!.PaidValue)
                });
            return Ok(result);
        }

        [HttpGet("conversion-indicators")]
        public async Task<IActionResult> GetConversionIndicators()
        {
            var total = await _context.Leads.CountAsync();
            var opportunities = await _context.Leads.CountAsync(l => l.Status == LeadStatus.Oportunidade || l.Opportunity != null);
            var converted = await _context.Leads.CountAsync(l => l.Status == LeadStatus.Venda);
            var lost = await _context.Leads.CountAsync(l => l.Status == LeadStatus.Perdido);

            return Ok(new
            {
                leadToOpportunity = total > 0 ? Math.Round((double)opportunities / total * 100, 1) : 0,
                opportunityToSale = opportunities > 0 ? Math.Round((double)converted / opportunities * 100, 1) : 0,
                globalConversion = total > 0 ? Math.Round((double)converted / total * 100, 1) : 0,
                lossRate = total > 0 ? Math.Round((double)lost / total * 100, 1) : 0
            });
        }

        [HttpGet("user-history/{userId:guid}")]
        public async Task<IActionResult> GetUserHistory(Guid userId)
        {
            var leads = await _context.Leads
                .Include(l => l.ConvertedClient)
                .Where(l => l.ResponsibleUserId == userId)
                .ToListAsync();

            var history = leads
                .GroupBy(l => l.CreatedAt.ToString("yyyy-MM"))
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    period = g.Key,
                    leads = g.Count(),
                    converted = g.Count(l => l.Status == LeadStatus.Venda),
                    revenue = g.Where(l => l.ConvertedClient != null).Sum(l => l.ConvertedClient!.PaidValue)
                });

            return Ok(history);
        }

        [HttpGet("user-sources/{userId:guid}")]
        public async Task<IActionResult> GetUserSources(Guid userId)
        {
            var leads = await _context.Leads
                .Include(l => l.Source)
                .Where(l => l.ResponsibleUserId == userId)
                .ToListAsync();

            var sources = leads
                .GroupBy(l => l.Source?.Name ?? "Sem origem")
                .Select(g => new
                {
                    source = g.Key,
                    count = g.Count(),
                    converted = g.Count(l => l.Status == LeadStatus.Venda)
                });

            return Ok(sources);
        }
    }
}
