using Lead2Buy.API.DTOs.BI;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InsightsController : ControllerBase
    {
        private readonly IInsightsService _service;

        public InsightsController(IInsightsService service)
        {
            _service = service;
        }

        [HttpGet("overview")]
        public async Task<ActionResult<AdminReportsOverviewDto>> GetOverview()
        {
            var insights = await _service.GetOverviewAsync();
            return Ok(insights);
        }

        [HttpGet("conversion")]
        public async Task<ActionResult<List<ConversionIndicatorsDto>>> GetConversionIndicators()
        {
            var insights = await _service.GetConversionIndicatorsAsync();
            return Ok(insights);
        }

        [HttpGet("team-performance")]
        public async Task<ActionResult<List<TeamPerformanceDto>>> GetTeamPerformance()
        {
            var insights = await _service.GetTeamPerformanceAsync();
            return Ok(insights);
        }

        // Removido campaign-performance pois não há método correspondente na interface/serviço

        [HttpGet("user-activity")]
        public async Task<ActionResult<List<UserActivityDto>>> GetUserActivity()
        {
            var insights = await _service.GetUserActivityAsync();
            return Ok(insights);
        }
    }
}
