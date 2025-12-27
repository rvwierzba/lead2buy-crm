using System;
using Lead2Buy.API.DTOs.Calendar;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/calendar")]
    [Authorize(Policy = "UserOrAdmin")]
    public class CalendarController : ControllerBase
    {
        private readonly ICalendarService _calendar;

        public CalendarController(ICalendarService calendar)
        {
            _calendar = calendar;
        }

        [HttpGet("daily")]
        public async Task<IActionResult> GetDaily(
            [FromQuery] DateTime date,
            [FromQuery] Guid? responsibleId)
        {
            var result = await _calendar.GetDailyCalendarAsync(date, responsibleId);
            return Ok(result);
        }

        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdue(
            [FromQuery] Guid? responsibleId,
            [FromQuery] DateTime? until)
        {
            var list = await _calendar.GetOverdueActionsAsync(responsibleId, until);
            return Ok(list);
        }
    }
}
