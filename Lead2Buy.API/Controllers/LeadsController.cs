using Lead2Buy.API.DTOs.Leads;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/leads")]
    [Authorize(Policy = "UserOrAdmin")]
    public class LeadsController : ControllerBase
    {
        private readonly ILeadService _leads;

        public LeadsController(ILeadService leads)
        {
            _leads = leads;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] LeadStatus? status,
            [FromQuery] Guid? responsibleId,
            [FromQuery] Guid? sourceId,
            [FromQuery] string? search)
        {
            var result = await _leads.GetAllAsync(status, responsibleId, sourceId, search);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var lead = await _leads.GetByIdAsync(id);

            if (lead == null)
                return NotFound();

            return Ok(lead);
        }

        [HttpPost]
        public async Task<IActionResult> Create(LeadCreateDto dto)
        {
            var created = await _leads.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, LeadUpdateDto dto)
        {
            var updated = await _leads.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _leads.DeleteAsync(id);
            return NoContent();
        }
    }
}
