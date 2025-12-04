using Lead2Buy.API.Services;
using Lead2Buy.API.DTOs.Campaign;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] // só admin pode gerenciar campanhas
    public class CampaignsController : ControllerBase
    {
        private readonly ICampaignService _service;

        public CampaignsController(ICampaignService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<CampaignDto>>> GetAll()
        {
            var campaigns = await _service.GetAllAsync();
            return Ok(campaigns);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CampaignDto>> GetById(Guid id)
        {
            var campaign = await _service.GetByIdAsync(id);
            return campaign == null ? NotFound() : Ok(campaign);
        }

        [HttpPost]
        public async Task<ActionResult<CampaignDto>> Create(CreateCampaignDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<CampaignDto>> Update(Guid id, UpdateCampaignDto dto)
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
