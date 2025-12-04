using Lead2Buy.API.Services;
using Lead2Buy.API.DTOs.Funnel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/funnel-stages")]
    [Authorize(Roles = "Admin")] // só admin pode gerenciar etapas
    public class FunnelStagesController : ControllerBase
    {
        private readonly IFunnelStageService _service;

        public FunnelStagesController(IFunnelStageService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<FunnelStageDto>>> GetAll()
        {
            var stages = await _service.GetAllAsync();
            return Ok(stages);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<FunnelStageDto>> GetById(Guid id)
        {
            var stage = await _service.GetByIdAsync(id);
            return stage == null ? NotFound() : Ok(stage);
        }

        [HttpPost]
        public async Task<ActionResult<FunnelStageDto>> Create(CreateFunnelStageDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<FunnelStageDto>> Update(Guid id, UpdateFunnelStageDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
