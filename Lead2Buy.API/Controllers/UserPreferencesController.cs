using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/userpreferences")]
    [Authorize(Policy = "UserOrAdmin")]
    public class UserPreferencesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public UserPreferencesController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("{userId:guid}")]
        public async Task<IActionResult> Get(Guid userId)
        {
            var pref = await _db.UserPreferences.FirstOrDefaultAsync(p => p.UserId == userId);
            if (pref == null)
            {
                pref = new UserPreference { UserId = userId };
            }
            return Ok(pref);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] UserPreferenceRequest dto)
        {
            var pref = await _db.UserPreferences.FirstOrDefaultAsync(p => p.UserId == dto.UserId);
            if (pref == null)
            {
                pref = new UserPreference { UserId = dto.UserId };
                _db.UserPreferences.Add(pref);
            }

            if (!string.IsNullOrWhiteSpace(dto.Theme)) pref.Theme = dto.Theme;
            if (dto.EmailNotifications.HasValue) pref.EmailNotifications = dto.EmailNotifications.Value;
            if (dto.PushNotifications.HasValue) pref.PushNotifications = dto.PushNotifications.Value;
            if (!string.IsNullOrWhiteSpace(dto.Language)) pref.Language = dto.Language;
            pref.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(pref);
        }
    }

    public class UserPreferenceRequest
    {
        public Guid UserId { get; set; }
        public string? Theme { get; set; }
        public bool? EmailNotifications { get; set; }
        public bool? PushNotifications { get; set; }
        public string? Language { get; set; }
    }
}
