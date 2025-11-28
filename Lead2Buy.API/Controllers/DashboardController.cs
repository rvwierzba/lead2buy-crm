using Lead2Buy.API.Services;
using Lead2Buy.API.Dtos.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // todos os endpoints exigem autenticação
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;

        public DashboardController(IDashboardService service)
        {
            _service = service;
        }

        /// <summary>
        /// Estatísticas gerais do dashboard (total de leads, oportunidades, tarefas etc.)
        /// </summary>
        [HttpGet("statistics")]
        public async Task<ActionResult<DashboardStatsDto>> GetStatistics()
        {
            var stats = await _service.GetStatisticsAsync();
            return Ok(stats);
        }

        /// <summary>
        /// Evolução de leads ao longo do tempo
        /// </summary>
        [HttpGet("leads-over-time")]
        public async Task<ActionResult<List<LeadsOverTimeDto>>> GetLeadsOverTime()
        {
            var result = await _service.GetLeadsOverTimeAsync();
            return Ok(result);
        }

        /// <summary>
        /// Performance por fonte de origem (Instagram, Google Ads, etc.)
        /// </summary>
        [HttpGet("performance-by-source")]
        public async Task<ActionResult<List<PerformanceBySourceDto>>> GetPerformanceBySource()
        {
            var performance = await _service.GetPerformanceBySourceAsync();
            return Ok(performance);
        }

        /// <summary>
        /// Contatos recentes
        /// </summary>
        [HttpGet("recent-contacts")]
        public async Task<ActionResult<List<RecentContactDto>>> GetRecentContacts()
        {
            var recentContacts = await _service.GetRecentContactsAsync();
            return Ok(recentContacts);
        }

        /// <summary>
        /// Tarefas futuras
        /// </summary>
        [HttpGet("upcoming-tasks")]
        public async Task<ActionResult<List<UpcomingTaskDto>>> GetUpcomingTasks()
        {
            var upcomingTasks = await _service.GetUpcomingTasksAsync();
            return Ok(upcomingTasks);
        }

        /// <summary>
        /// Estatísticas administrativas (somente Admin)
        /// </summary>
        [HttpGet("admin-statistics")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<object>> GetAdminStatistics()
        {
            var adminStats = await _service.GetAdminStatisticsAsync();
            return Ok(adminStats);
        }
    }
}
