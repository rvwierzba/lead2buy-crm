using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.DTOs.Interaction;
using Lead2Buy.API.DTOs.Timeline;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LeadsController : ControllerBase
    {
        private readonly ILeadsService _service;

        public LeadsController(ILeadsService service)
        {
            _service = service;
        }

        // GET /api/leads?search=...&stageId=...
        [HttpGet]
        public async Task<IActionResult> GetLeads([FromQuery] string? search = null, [FromQuery] Guid? stageId = null)
        {
            var leads = await _service.GetLeadsAsync(search, stageId);
            return Ok(leads);
        }

        // GET /api/leads/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLeadById(Guid id)
        {
            var lead = await _service.GetLeadByIdAsync(id);
            return lead is null ? NotFound("Lead não encontrado.") : Ok(lead);
        }

        // POST /api/leads
        [HttpPost]
        public async Task<IActionResult> CreateLead(LeadCreateDto request)
        {
            // UserId do usuário logado, se existir
            var userIdClaim = User.FindFirst("sub")?.Value;
            Guid? responsibleUserId = null;

            if (!string.IsNullOrWhiteSpace(userIdClaim) && Guid.TryParse(userIdClaim, out var parsedUserId))
                responsibleUserId = parsedUserId;

            request.ResponsibleUserId = responsibleUserId;

            var lead = await _service.CreateLeadAsync(request);

            return CreatedAtAction(nameof(GetLeadById), new { id = lead.Id }, lead);
        }

        // PUT /api/leads/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLead(Guid id, LeadUpdateDto request)
        {
            var lead = await _service.UpdateLeadAsync(id, request);
            return lead is null ? NotFound("Lead não encontrado.") : Ok(lead);
        }

        // DELETE /api/leads/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLead(Guid id)
        {
            var deleted = await _service.DeleteLeadAsync(id);
            return deleted ? NoContent() : NotFound("Lead não encontrado.");
        }

        // POST /api/leads/{leadId}/interactions
        [HttpPost("{leadId}/interactions")]
        public async Task<IActionResult> AddInteraction(Guid leadId, CreateInteractionDto request)
        {
            var interaction = await _service.AddInteractionAsync(leadId, request);
            return interaction is null
                ? NotFound("Lead não encontrado.")
                : CreatedAtAction(nameof(GetLeadById), new { id = leadId }, interaction);
        }

        // GET /api/leads/{leadId}/timeline
        [HttpGet("{leadId}/timeline")]
        public async Task<IActionResult> GetTimeline(Guid leadId)
        {
            var timeline = await _service.GetTimelineAsync(leadId);
            return Ok(timeline);
        }


        [HttpPost("{leadId}/move-stage/{newStageId}")]
        public async Task<IActionResult> MoveStage(Guid leadId, Guid newStageId)
        {
            var ok = await _service.MoveToStageAsync(leadId, newStageId);
            return ok ? Ok() : NotFound("Lead ou estágio não encontrado.");
        }
    }
}
