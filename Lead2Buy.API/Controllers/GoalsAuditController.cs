using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Lead2Buy.API.Data;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/goals/audit")]
    [Authorize(Roles = "Admin")]
    public class GoalsAuditController : ControllerBase
    {
        private readonly IGoalAuditService _auditService;

        public GoalsAuditController(IGoalAuditService auditService)
        {
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> List(
            [FromQuery] string period,
            [FromQuery] Guid? userId,
            [FromQuery] string type,
            [FromQuery] string action)
        {
            var result = await _auditService.ListAsync(period, userId, type, action);
            return Ok(result);
        }
    }
}
