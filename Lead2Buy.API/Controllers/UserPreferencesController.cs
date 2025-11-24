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
        return Ok(prefs ?? new UserPreferencesDto { UserId = userId, ActiveWidgets = new() });
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] UserPreferencesDto dto)
    {
        await _service.SaveAsync(dto);
        return NoContent();
    }
}
