using Lead2Buy.API.DTOs.User;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lead2Buy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserDto dto)
        {
            var (success, error) = await _service.RegisterAsync(dto);
            if (!success)
                return BadRequest(new { message = error });

            return Ok(new { message = "Usuário registrado com sucesso." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserDto dto)
        {
            var token = await _service.LoginAsync(dto);
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "E-mail ou senha inválidos." });

            return Ok(new { token });
        }
    }
}
