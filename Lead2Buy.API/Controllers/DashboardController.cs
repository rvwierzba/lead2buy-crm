using System;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize(Policy = "UserOrAdmin")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboard;

        public DashboardController(IDashboardService dashboard)
        {
            _dashboard = dashboard;
        }

        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview([FromQuery] DateTime? referenceDate)
        {
            var result = await _dashboard.GetOverviewAsync(referenceDate);
            return Ok(result);
        }
    }
}
