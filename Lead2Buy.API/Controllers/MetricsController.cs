using Lead2Buy.API.Services;
using Lead2Buy.API.DTOs.BI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // todos exigem autenticação
    public class MetricsController : ControllerBase
    {
        private readonly IMetricsService _service;

        public MetricsController(IMetricsService service)
        {
            _service = service;
        }

        /// <summary>
        /// Resumo do funil: quantos contatos estão em cada etapa.
        /// </summary>
        [HttpGet("funnel-summary")]
        public async Task<ActionResult<List<FunnelSummaryDto>>> GetFunnelSummary()
        {
            var summary = await _service.GetFunnelSummaryAsync();
            return Ok(summary);
        }

        /// <summary>
        /// Atividades realizadas por usuário nos últimos X dias.
        /// </summary>
        [HttpGet("user-activities")]
        public async Task<ActionResult<List<UserActivityDto>>> GetUserActivities([FromQuery] int days = 30)
        {
            var activities = await _service.GetUserActivitiesAsync(days);
            return Ok(activities);
        }

        /// <summary>
        /// Taxa de conversão: quantos contatos chegaram à última etapa do funil.
        /// </summary>
        [HttpGet("conversion-rate")]
        public async Task<ActionResult<double>> GetConversionRate()
        {
            var rate = await _service.GetConversionRateAsync();
            return Ok(new { conversionRate = rate });
        }

        /// <summary>
        /// Relatórios globais administrativos (somente Admin).
        /// </summary>
        [HttpGet("admin-reports")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AdminReportsOverviewDto>> GetAdminReports()
        {
            var reports = await _service.GetAdminReportsOverviewAsync();
            return Ok(reports);
        }

        /// <summary>
        /// Performance por equipe.
        /// </summary>
        [HttpGet("team-performance")]
        public async Task<ActionResult<IEnumerable<TeamPerformanceDto>>> GetTeamPerformance([FromQuery] string? team = null)
        {
            var performance = await _service.GetTeamPerformanceAsync(team);
            return Ok(performance);
        }

        /// <summary>
        /// Performance por campanha.
        /// </summary>
        [HttpGet("campaign-performance")]
        public async Task<ActionResult<IEnumerable<CampaignPerformanceDto>>> GetCampaignPerformance()
        {
            var performance = await _service.GetCampaignPerformanceAsync();
            return Ok(performance);
        }

        /// <summary>
        /// Indicadores de conversão.
        /// </summary>
        [HttpGet("conversion-indicators")]
        public async Task<ActionResult<ConversionIndicatorsDto>> GetConversionIndicators()
        {
            var indicators = await _service.GetConversionIndicatorsAsync();
            return Ok(indicators);
        }
    }
}
