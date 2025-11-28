using Microsoft.AspNetCore.Mvc;
using Lead2Buy.API.Services;
using Lead2Buy.API.DTOs.User;

namespace Lead2Buy.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserPreferencesController : ControllerBase
{
    private readonly IUserPreferencesService _service;

    public UserPreferencesController(IUserPreferencesService service)
    {
        _service = service;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> Get(string userId)
    {
        var prefs = await _service.GetAsync(userId);
        return prefs is null
            ? NotFound($"Nenhuma preferência encontrada para o usuário {userId}.")
            : Ok(prefs);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] UserPreferencesDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.UserId))
            return BadRequest("UserId é obrigatório.");

        await _service.SaveAsync(dto);
        return CreatedAtAction(nameof(Get), new { userId = dto.UserId }, dto);
    }

    [HttpPut("{userId}")]
    public async Task<IActionResult> Put(string userId, [FromBody] UserPreferencesDto dto)
    {
        if (userId != dto.UserId)
            return BadRequest("UserId da URL e do corpo não coincidem.");

        await _service.SaveAsync(dto);
        return Ok(dto);
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> Delete(string userId)
    {
        var prefs = await _service.GetAsync(userId);
        if (prefs is null)
            return NotFound($"Nenhuma preferência encontrada para o usuário {userId}.");

        await _service.DeleteAsync(userId);
        return NoContent();
    }
}
