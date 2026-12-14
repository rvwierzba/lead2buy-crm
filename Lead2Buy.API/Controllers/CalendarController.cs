using System;
using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/calendar")]
    [Authorize(Policy = "UserOrAdmin")]
    public class CalendarController : ControllerBase
    {
        private readonly ICalendarService _calendar;
        private readonly AppDbContext _db;

        public CalendarController(ICalendarService calendar, AppDbContext db)
        {
            _calendar = calendar;
            _db = db;
        }

        [HttpGet]
        [HttpGet("events")]
        public async Task<IActionResult> GetEvents([FromQuery] int? month, [FromQuery] int? year)
        {
            var actionsQuery = _db.Actions.Include(a => a.Lead).AsQueryable();
            var appointmentsQuery = _db.Appointments.Include(a => a.Lead).AsQueryable();

            if (month.HasValue && year.HasValue)
            {
                var start = new DateTime(year.Value, month.Value, 1, 0, 0, 0, DateTimeKind.Utc);
                var end = start.AddMonths(1);
                actionsQuery = actionsQuery.Where(a => a.ScheduledFor >= start && a.ScheduledFor < end);
                appointmentsQuery = appointmentsQuery.Where(a => a.ScheduledAt >= start && a.ScheduledAt < end);
            }

            var actions = await actionsQuery
                .Where(a => a.ScheduledFor != null)
                .Select(a => new
                {
                    id = a.Id,
                    title = string.IsNullOrWhiteSpace(a.Notes) ? $"{a.Type} - {a.Lead.Name}" : a.Notes,
                    date = a.ScheduledFor!.Value,
                    leadId = a.LeadId,
                    leadName = a.Lead.Name,
                    type = a.Type.ToString(),
                    status = a.Status.ToString(),
                    source = "action"
                })
                .ToListAsync();

            var appointments = await appointmentsQuery
                .Select(ap => new
                {
                    id = ap.Id,
                    title = $"Reunião - {ap.Lead.Name}",
                    date = ap.ScheduledAt,
                    leadId = ap.LeadId,
                    leadName = ap.Lead.Name,
                    type = "Appointment",
                    status = ap.Attended == true ? "Completed" : "Pending",
                    source = "appointment"
                })
                .ToListAsync();

            var combined = actions.Cast<object>().Concat(appointments).ToList();
            return Ok(combined);
        }

        [HttpPost]
        [HttpPost("events")]
        public async Task<IActionResult> CreateEvent([FromBody] CalendarEventRequest dto)
        {
            var leadId = dto.LeadId;
            if (leadId == null || leadId == Guid.Empty)
            {
                var firstLead = await _db.Leads.FirstOrDefaultAsync();
                if (firstLead == null)
                    return BadRequest(new { message = "É necessário cadastrar um lead antes de criar um evento." });
                leadId = firstLead.Id;
            }

            var action = new ActionItem
            {
                Id = Guid.NewGuid(),
                LeadId = leadId.Value,
                Type = ActionType.FollowUp,
                Status = ActionStatus.Pending,
                ScheduledFor = dto.Date ?? DateTime.UtcNow,
                Notes = dto.Title ?? dto.Description ?? "Evento agendado",
                CreatedAt = DateTime.UtcNow
            };

            _db.Actions.Add(action);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                id = action.Id,
                title = action.Notes,
                date = action.ScheduledFor,
                leadId = action.LeadId,
                type = action.Type.ToString(),
                status = action.Status.ToString()
            });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateEvent(Guid id, [FromBody] CalendarEventRequest dto)
        {
            var action = await _db.Actions.FirstOrDefaultAsync(a => a.Id == id);
            if (action != null)
            {
                if (!string.IsNullOrWhiteSpace(dto.Title)) action.Notes = dto.Title;
                if (dto.Date.HasValue) action.ScheduledFor = dto.Date.Value;
                await _db.SaveChangesAsync();
                return Ok(new { id = action.Id, title = action.Notes, date = action.ScheduledFor, leadId = action.LeadId });
            }

            var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id);
            if (appt != null)
            {
                if (dto.Date.HasValue) appt.ScheduledAt = dto.Date.Value;
                await _db.SaveChangesAsync();
                return Ok(new { id = appt.Id, title = dto.Title ?? "Reunião", date = appt.ScheduledAt, leadId = appt.LeadId });
            }

            return NotFound();
        }

        [HttpDelete("{id:guid}")]
        [HttpDelete("events/{id:guid}")]
        public async Task<IActionResult> DeleteEvent(Guid id)
        {
            var action = await _db.Actions.FirstOrDefaultAsync(a => a.Id == id);
            if (action != null)
            {
                _db.Actions.Remove(action);
                await _db.SaveChangesAsync();
                return NoContent();
            }

            var appt = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id);
            if (appt != null)
            {
                _db.Appointments.Remove(appt);
                await _db.SaveChangesAsync();
                return NoContent();
            }

            return NotFound();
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

    public class CalendarEventRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? Date { get; set; }
        public Guid? LeadId { get; set; }
    }
}
