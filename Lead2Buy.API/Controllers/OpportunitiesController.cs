using Lead2Buy.API.DTOs.Opportunities;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/opportunities")]
    [Authorize(Policy = "UserOrAdmin")]
    public class OpportunitiesController : ControllerBase
    {
        private readonly IOpportunityService _opportunities;

        public OpportunitiesController(IOpportunityService opportunities)
        {
            _opportunities = opportunities;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var opp = await _opportunities.GetByIdAsync(id);
            if (opp == null) return NotFound();
            return Ok(opp);
        }

        [HttpGet("by-lead/{leadId:guid}")]
        public async Task<IActionResult> GetByLead(Guid leadId)
        {
            var opp = await _opportunities.GetByLeadIdAsync(leadId);
            if (opp == null) return NotFound();
            return Ok(opp);
        }

        [HttpPost]
        public async Task<IActionResult> Create(OpportunityCreateDto dto)
        {
            var created = await _opportunities.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, OpportunityUpdateDto dto)
        {
            var updated = await _opportunities.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _opportunities.DeleteAsync(id);
            return NoContent();
        }
    }
}
