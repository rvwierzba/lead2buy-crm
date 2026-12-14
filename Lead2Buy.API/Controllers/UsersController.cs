using System.Security.Claims;
using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.Users;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Policy = "UserOrAdmin")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _users;
        private readonly AppDbContext _db;

        public UserController(IUserService users, AppDbContext db)
        {
            _users = users;
            _db = db;
        }

        private Guid GetCompanyId()
        {
            var claim = User.FindFirst("companyId");
            return Guid.Parse(claim!.Value);
        }

        private Guid GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return Guid.Parse(claim!.Value);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var companyId = GetCompanyId();
            var users = await _users.GetUsersByCompanyAsync(companyId);
            return Ok(users);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var companyId = GetCompanyId();
            var user = await _db.Users
                .Where(u => u.Id == id && u.CompanyId == companyId)
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Email,
                    Role = u.Role.ToString(),
                    u.IsActive,
                    u.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserDto dto)
        {
            var companyId = GetCompanyId();
            await _users.UpdateUserAsync(companyId, id, dto);
            return Ok(new { message = "Usuário atualizado com sucesso." });
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var companyId = GetCompanyId();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id && u.CompanyId == companyId);
            if (user == null)
                return NotFound();

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("update-email")]
        public async Task<IActionResult> UpdateEmail([FromBody] UpdateEmailRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NewEmail))
                return BadRequest(new { message = "Novo email é obrigatório." });

            var userId = GetUserId();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return NotFound();

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                return Unauthorized(new { message = "Senha atual incorreta." });

            if (await _db.Users.AnyAsync(u => u.Email == dto.NewEmail && u.Id != userId))
                return BadRequest(new { message = "Este email já está em uso." });

            user.Email = dto.NewEmail.Trim();
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new { message = "Email atualizado com sucesso.", email = user.Email });
        }

        [HttpPut("update-password")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 6)
                return BadRequest(new { message = "A nova senha deve ter pelo menos 6 caracteres." });

            var userId = GetUserId();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return NotFound();

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                return Unauthorized(new { message = "Senha atual incorreta." });

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new { message = "Senha atualizada com sucesso." });
        }
    }

    public class UpdateEmailRequest
    {
        public string NewEmail { get; set; } = string.Empty;
        public string CurrentPassword { get; set; } = string.Empty;
    }

    public class UpdatePasswordRequest
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}
