using Lead2Buy.API.DTOs.Users;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Policy = "AdminOnly")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _users;

        public UserController(IUserService users)
        {
            _users = users;
        }

        private Guid GetCompanyId()
        {
            var claim = User.FindFirst("companyId");
            return Guid.Parse(claim!.Value);
        }

        // ============================================================
        // LISTAR USUÁRIOS DA EMPRESA
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var companyId = GetCompanyId();
            var users = await _users.GetUsersByCompanyAsync(companyId);
            return Ok(users);
        }

        // ============================================================
        // ATUALIZAR USUÁRIO
        // ============================================================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserDto dto)
        {
            var companyId = GetCompanyId();
            await _users.UpdateUserAsync(companyId, id, dto);
            return Ok(new { message = "Usuário atualizado com sucesso." });
        }
    }
}
