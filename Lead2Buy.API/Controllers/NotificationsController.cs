using System.Security.Claims;
using Lead2Buy.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize(Policy = "UserOrAdmin")]
    public class NotificationsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public NotificationsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid.TryParse(userIdStr, out var userId);

            var items = await _db.Notifications
                .Where(n => n.UserId == null || n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .ToListAsync();

            return Ok(items);
        }

        [HttpPost("{id:guid}/read")]
        public async Task<IActionResult> MarkAsRead(Guid id)
        {
            var item = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == id);
            if (item == null) return NotFound();

            item.IsRead = true;
            await _db.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var item = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == id);
            if (item == null) return NotFound();

            _db.Notifications.Remove(item);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
