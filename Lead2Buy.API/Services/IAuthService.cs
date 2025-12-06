using Lead2Buy.API.DTOs.User;

namespace Lead2Buy.API.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// Registra um novo usuário no sistema.
        /// Retorna (success, error) indicando se o registro foi bem-sucedido.
        /// </summary>
        Task<(bool success, string? error)> RegisterAsync(RegisterUserDto dto);

        /// <summary>
        /// Realiza login com e-mail e senha.
        /// Retorna o token JWT se credenciais válidas, ou null se inválidas.
        /// </summary>
        Task<string?> LoginAsync(LoginUserDto dto);
    }
}
