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
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new
                {
                    message = "Dados inválidos: e-mail e senha são obrigatórios.",
                    developerHint = "Verifique o payload do request. Campos: name, email, password."
                });
            }

            var (success, error) = await _service.RegisterAsync(dto);
            if (!success)
            {
                return BadRequest(new
                {
                    message = error ?? "Não foi possível registrar o usuário.",
                    developerHint = "Usuário duplicado ou erro ao persistir no banco."
                });
            }

            return Ok(new { message = "Usuário registrado com sucesso." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new
                {
                    message = "Dados inválidos: e-mail e senha são obrigatórios.",
                    developerHint = "Verifique o payload do request. Campos: email, password."
                });
            }

            var result = await _service.LoginAsync(dto);

            if (result == null || string.IsNullOrEmpty(result.Token))
            {
                return Unauthorized(new
                {
                    message = "E-mail ou senha inválidos.",
                    developerHint = "Login falhou: usuário não encontrado ou senha incorreta."
                });
            }

            // Retorna token + dados básicos do usuário
            return Ok(result);
        }
    }
}
