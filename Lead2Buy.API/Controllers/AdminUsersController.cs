using Lead2Buy.API.Services;
using Lead2Buy.API.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")] // Somente administradores podem acessar
    public class AdminUsersController : ControllerBase
    {
        private readonly IUserService _service;

        public AdminUsersController(IUserService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todos os usuários do sistema (somente Admin).
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetUsers()
        {
            var users = await _service.GetAllUsersAsync();

            var result = users.Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                IsAdmin = u.IsAdmin
                // ⚡ Role não precisa ser setado manualmente, é derivado do IsAdmin
            }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Exclui um usuário pelo ID (somente Admin).
        /// </summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var deleted = await _service.DeleteUserAsync(id);
            if (!deleted)
                return NotFound(new { message = "Usuário não encontrado." });

            return NoContent();
        }

        /// <summary>
        /// Define ou remove privilégios de administrador para um usuário.
        /// </summary>
        [HttpPut("{id:guid}/set-admin")]
        public async Task<ActionResult<UserAdminDto>> SetAdmin(Guid id, [FromQuery] bool isAdmin)
        {
            var user = await _service.SetAdminAsync(id, isAdmin);
            if (user == null)
                return NotFound(new { message = "Usuário não encontrado." });

            var result = new UserAdminDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
                // ⚡ Role não precisa ser setado manualmente
            };

            return Ok(result);
        }
    }
}
