using Lead2Buy.API.DTOs.Actions;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/actions")]
    [Authorize(Policy = "UserOrAdmin")]
    public class ActionsController : ControllerBase
    {
        private readonly IActionService _actions;

        public ActionsController(IActionService actions)
        {
            _actions = actions;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var action = await _actions.GetByIdAsync(id);
            if (action == null) return NotFound();
            return Ok(action);
        }

        [HttpGet("by-lead/{leadId:guid}")]
        public async Task<IActionResult> GetByLead(Guid leadId)
        {
            var list = await _actions.GetByLeadAsync(leadId);
            return Ok(list);
        }

        [HttpGet("by-date")]
        public async Task<IActionResult> GetByDate(
            [FromQuery] DateTime date,
            [FromQuery] Guid? responsibleId,
            [FromQuery] ActionStatus? status,
            [FromQuery] ActionType? type)
        {
            var list = await _actions.GetByDateAndResponsibleAsync(date, responsibleId, status, type);
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ActionCreateDto dto)
        {
            var created = await _actions.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, ActionUpdateDto dto)
        {
            var updated = await _actions.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _actions.DeleteAsync(id);
            return NoContent();
        }
    }
}
