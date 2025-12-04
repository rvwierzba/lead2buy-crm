using Lead2Buy.API.Services;
using Lead2Buy.API.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // exige login
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        // 👇 Apenas Admin pode listar todos os usuários
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<UserAdminDto>>> GetAllUsers()
        {
            var users = await _service.GetAllUsersAsync();

            var result = users.Select(u => new UserAdminDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.IsAdmin ? "Admin" : "User"
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserById(Guid id)
        {
            var user = await _service.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            var dto = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsAdmin = user.IsAdmin
            };

            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserDto>> UpdateUser(Guid id, [FromBody] UserUpdateDto updateDto)
        {
            var userModel = new Models.User
            {
                Id = id,
                Name = updateDto.Name,
                Email = updateDto.Email
            };

            var updated = await _service.UpdateUserAsync(id, userModel);
            if (updated == null) return NotFound();

            var dto = new UserDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Email = updated.Email,
                IsAdmin = updated.IsAdmin
            };

            return Ok(dto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // 👈 apenas admin pode deletar
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var deleted = await _service.DeleteUserAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        // 👇 Endpoint para o próprio usuário ver seu perfil
        [HttpGet("me")]
        public async Task<ActionResult<UserDto>> GetMyProfile()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _service.GetUserByIdAsync(userId);
            if (user == null) return NotFound();

            var dto = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsAdmin = user.IsAdmin
            };

            return Ok(dto);
        }

        // 👇 Endpoint para promover/demover admin (apenas admin pode usar)
        [HttpPut("{id}/set-admin")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserAdminDto>> SetAdmin(Guid id, [FromQuery] bool isAdmin)
        {
            var user = await _service.SetAdminAsync(id, isAdmin);
            if (user == null) return NotFound();

            var dto = new UserAdminDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.IsAdmin ? "Admin" : "User"
            };

            return Ok(dto);
        }
    }
}
