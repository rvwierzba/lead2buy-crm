using Lead2Buy.API.Dtos.User;
using Lead2Buy.API.Models;

namespace Lead2Buy.API.Services;

public interface IAuthService
{
    /// <summary>
    /// Registra um novo usuário.
    /// </summary>
    /// <param name="dto">Dados de registro</param>
    /// <returns>Tuple indicando sucesso e mensagem de erro (se houver)</returns>
    Task<(bool success, string? error)> RegisterAsync(RegisterUserDto dto);

    /// <summary>
    /// Valida credenciais e retorna o token JWT emitido.
    /// </summary>
    /// <param name="dto">Credenciais de login</param>
    /// <returns>Token JWT ou null se inválido</returns>
    Task<string?> LoginAsync(LoginUserDto dto);

    /// <summary>
    /// Valida credenciais e retorna o usuário autenticado (sem emitir token).
    /// Útil para controllers que precisam gerar o JWT com claims personalizados.
    /// </summary>
    /// <param name="dto">Credenciais de login</param>
    /// <returns>Usuário autenticado ou null</returns>
    Task<UserAuthDto?> ValidateCredentialsAsync(LoginUserDto dto);
}
