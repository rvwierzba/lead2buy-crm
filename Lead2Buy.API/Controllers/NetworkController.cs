using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/network")]
    [Authorize(Policy = "UserOrAdmin")]
    public class NetworkController : ControllerBase
    {
        private readonly AppDbContext _db;

        public NetworkController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.NetworkContacts
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] NetworkContactRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { message = "Nome é obrigatório." });

            var contact = new NetworkContact
            {
                Name = dto.Name.Trim(),
                Company = dto.Company?.Trim(),
                Email = dto.Email?.Trim(),
                Phone = dto.Phone?.Trim(),
                Role = dto.Role?.Trim(),
                Notes = dto.Notes?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _db.NetworkContacts.Add(contact);
            await _db.SaveChangesAsync();

            return Ok(contact);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] NetworkContactRequest dto)
        {
            var contact = await _db.NetworkContacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Name)) contact.Name = dto.Name.Trim();
            contact.Company = dto.Company?.Trim();
            contact.Email = dto.Email?.Trim();
            contact.Phone = dto.Phone?.Trim();
            contact.Role = dto.Role?.Trim();
            contact.Notes = dto.Notes?.Trim();

            await _db.SaveChangesAsync();
            return Ok(contact);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var contact = await _db.NetworkContacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null) return NotFound();

            _db.NetworkContacts.Remove(contact);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }

    public class NetworkContactRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Company { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Role { get; set; }
        public string? Notes { get; set; }
    }
}
