using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    [Authorize(Policy = "UserOrAdmin")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TasksController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("lead/{leadId:guid}")]
        public async Task<IActionResult> GetByLead(Guid leadId)
        {
            var tasks = await _db.Actions
                .Where(a => a.LeadId == leadId)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new
                {
                    id = a.Id,
                    leadId = a.LeadId,
                    title = string.IsNullOrWhiteSpace(a.Notes) ? a.Type.ToString() : a.Notes,
                    notes = a.Notes,
                    type = a.Type.ToString(),
                    status = a.Status.ToString(),
                    completed = a.Status == ActionStatus.Completed,
                    dueDate = a.ScheduledFor,
                    scheduledFor = a.ScheduledFor,
                    createdAt = a.CreatedAt
                })
                .ToListAsync();

            return Ok(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TaskRequestDto dto)
        {
            if (dto.LeadId == Guid.Empty)
                return BadRequest(new { message = "LeadId é obrigatório." });

            var action = new ActionItem
            {
                Id = Guid.NewGuid(),
                LeadId = dto.LeadId,
                Type = dto.Type ?? ActionType.FollowUp,
                Status = dto.Completed == true ? ActionStatus.Completed : ActionStatus.Pending,
                ScheduledFor = dto.DueDate ?? dto.ScheduledFor ?? DateTime.UtcNow.AddDays(1),
                Notes = dto.Title ?? dto.Notes ?? "Tarefa",
                CreatedAt = DateTime.UtcNow
            };

            _db.Actions.Add(action);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                id = action.Id,
                leadId = action.LeadId,
                title = action.Notes,
                notes = action.Notes,
                type = action.Type.ToString(),
                status = action.Status.ToString(),
                completed = action.Status == ActionStatus.Completed,
                dueDate = action.ScheduledFor,
                createdAt = action.CreatedAt
            });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] TaskRequestDto dto)
        {
            var action = await _db.Actions.FirstOrDefaultAsync(a => a.Id == id);
            if (action == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Title)) action.Notes = dto.Title;
            else if (!string.IsNullOrWhiteSpace(dto.Notes)) action.Notes = dto.Notes;

            if (dto.DueDate.HasValue || dto.ScheduledFor.HasValue)
                action.ScheduledFor = dto.DueDate ?? dto.ScheduledFor;

            if (dto.Completed.HasValue)
            {
                action.Status = dto.Completed.Value ? ActionStatus.Completed : ActionStatus.Pending;
                action.CompletedAt = dto.Completed.Value ? DateTime.UtcNow : null;
            }

            await _db.SaveChangesAsync();

            return Ok(new
            {
                id = action.Id,
                leadId = action.LeadId,
                title = action.Notes,
                notes = action.Notes,
                type = action.Type.ToString(),
                status = action.Status.ToString(),
                completed = action.Status == ActionStatus.Completed,
                dueDate = action.ScheduledFor,
                createdAt = action.CreatedAt
            });
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var action = await _db.Actions.FirstOrDefaultAsync(a => a.Id == id);
            if (action == null) return NotFound();

            _db.Actions.Remove(action);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }

    public class TaskRequestDto
    {
        public Guid LeadId { get; set; }
        public string? Title { get; set; }
        public string? Notes { get; set; }
        public ActionType? Type { get; set; }
        public bool? Completed { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ScheduledFor { get; set; }
    }
}
