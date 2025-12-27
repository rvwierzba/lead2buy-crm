using System;
using Lead2Buy.API.DTOs.ConvertedClients;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/converted-clients")]
    [Authorize(Policy = "UserOrAdmin")]
    public class ConvertedClientsController : ControllerBase
    {
        private readonly IConvertedClientService _clients;

        public ConvertedClientsController(IConvertedClientService clients)
        {
            _clients = clients;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var client = await _clients.GetByIdAsync(id);
            if (client == null) return NotFound();
            return Ok(client);
        }

        [HttpGet("by-lead/{leadId:guid}")]
        public async Task<IActionResult> GetByLead(Guid leadId)
        {
            var client = await _clients.GetByLeadIdAsync(leadId);
            if (client == null) return NotFound();
            return Ok(client);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ConvertedClientCreateDto dto)
        {
            var created = await _clients.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, ConvertedClientUpdateDto dto)
        {
            var updated = await _clients.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _clients.DeleteAsync(id);
            return NoContent();
        }
    }
}
