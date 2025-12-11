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

        // ✅ Apenas Admin pode listar todos os usuários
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

        // ✅ Buscar usuário por ID (acessível a qualquer autenticado)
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

        // ✅ Atualizar dados de usuário
        [HttpPut("{id}")]
        public async Task<ActionResult<UserDto>> UpdateUser(Guid id, [FromBody] UserUpdateDto updateDto)
        {
            var updated = await _service.UpdateUserAsync(id, updateDto);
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

        // ✅ Apenas Admin pode deletar usuários
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var deleted = await _service.DeleteUserAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        // ✅ Endpoint para o próprio usuário ver seu perfil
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

        // ✅ Promover/demover admin (apenas admin)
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

        // ✅ ✅ ✅ NOVO ENDPOINT — Criar Administrador
        [HttpPost("create-admin")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserAdminDto>> CreateAdmin([FromBody] CreateAdminDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var user = await _service.CreateAdminAsync(dto);

                var result = new UserAdminDto
                {
                    Id = user!.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = "Admin"
                };

                return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                // Email duplicado
                return Conflict(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Erro ao criar administrador." });
            }
        }
    }
}
