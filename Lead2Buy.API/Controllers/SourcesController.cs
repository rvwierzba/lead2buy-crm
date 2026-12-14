using Lead2Buy.API.DTOs.Sources;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/sources")]
    [Route("api/lead-sources")]
    public class SourcesController : ControllerBase
    {
        private readonly ISourceService _sources;

        public SourcesController(ISourceService sources)
        {
            _sources = sources;
        }

        // Dropdown de origens (usuário comum pode usar)
        [HttpGet]
        [Authorize(Policy = "UserOrAdmin")]
        public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = false)
        {
            var list = await _sources.GetAllAsync(includeInactive);
            return Ok(list);
        }

        // CRUD completo só para admin
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create(LeadSourceCreateDto dto)
        {
            var created = await _sources.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var source = await _sources.GetByIdAsync(id);
            if (source == null) return NotFound();
            return Ok(source);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(Guid id, LeadSourceUpdateDto dto)
        {
            var updated = await _sources.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _sources.DeleteAsync(id);
            return NoContent();
        }
    }
}
