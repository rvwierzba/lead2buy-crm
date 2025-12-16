using Lead2Buy.API.Services;
using Lead2Buy.API.DTOs.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;

        public DashboardController(IDashboardService service)
        {
            _service = service;
        }

        // ✅ Estatísticas gerais
        [HttpGet("statistics")]
        public async Task<ActionResult<DashboardStatsDto>> GetStatistics()
        {
            var stats = await _service.GetStatisticsAsync();
            return Ok(stats);
        }

        // ✅ Evolução de LEADS ao longo do tempo
        [HttpGet("leads-over-time")]
        public async Task<ActionResult<List<LeadsOverTimeDto>>> GetLeadsOverTime()
        {
            var result = await _service.GetLeadsOverTimeAsync();
            return Ok(result);
        }

        // ✅ Performance por fonte de LEADS
        [HttpGet("performance-by-source")]
        public async Task<ActionResult<List<PerformanceBySourceDto>>> GetPerformanceBySource()
        {
            var performance = await _service.GetPerformanceBySourceAsync();
            return Ok(performance);
        }

        // ✅ LEADS recentes (CORRIGIDO)
        [HttpGet("recent-leads")]
        public async Task<ActionResult<List<RecentLeadDto>>> GetRecentLeads()
        {
            var recentLeads = await _service.GetRecentLeadsAsync();
            return Ok(recentLeads);
        }

        // ✅ Tarefas futuras
        [HttpGet("upcoming-tasks")]
        public async Task<ActionResult<List<UpcomingTaskDto>>> GetUpcomingTasks()
        {
            var upcomingTasks = await _service.GetUpcomingTasksAsync();
            return Ok(upcomingTasks);
        }

        // ✅ Estatísticas administrativas
        [HttpGet("admin-statistics")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<object>> GetAdminStatistics()
        {
            var adminStats = await _service.GetAdminStatisticsAsync();
            return Ok(adminStats);
        }
    }
}
