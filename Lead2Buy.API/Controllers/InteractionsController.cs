using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/interactions")]
    [Authorize(Policy = "UserOrAdmin")]
    public class InteractionsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public InteractionsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("lead/{leadId:guid}")]
        public async Task<IActionResult> GetByLead(Guid leadId)
        {
            var items = await _db.Interactions
                .Where(i => i.LeadId == leadId)
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => new
                {
                    id = i.Id,
                    leadId = i.LeadId,
                    type = i.Type.ToString(),
                    result = i.Result,
                    notes = i.Result,
                    createdAt = i.CreatedAt
                })
                .ToListAsync();

            return Ok(items);
        }

        [HttpPost("lead/{leadId:guid}")]
        public async Task<IActionResult> Create(Guid leadId, [FromBody] InteractionCreateDto dto)
        {
            var leadExists = await _db.Leads.AnyAsync(l => l.Id == leadId);
            if (!leadExists)
                return NotFound(new { message = "Lead não encontrado." });

            var interaction = new Interaction
            {
                Id = Guid.NewGuid(),
                LeadId = leadId,
                Type = dto.Type,
                Result = dto.Result ?? dto.Notes ?? "Interação registrada",
                CreatedAt = DateTime.UtcNow
            };

            _db.Interactions.Add(interaction);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                id = interaction.Id,
                leadId = interaction.LeadId,
                type = interaction.Type.ToString(),
                result = interaction.Result,
                notes = interaction.Result,
                createdAt = interaction.CreatedAt
            });
        }
    }

    public class InteractionCreateDto
    {
        public InteractionType Type { get; set; } = InteractionType.Call;
        public string? Result { get; set; }
        public string? Notes { get; set; }
    }
}
