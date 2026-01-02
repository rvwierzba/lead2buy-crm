using Lead2Buy.API.DTOs.Auth;

namespace Lead2Buy.API.Services.Interfaces
{
    public interface IAuthService
    {
        /// <summary>
        /// Registra um novo usuário e cria/vincula a empresa automaticamente.
        /// </summary>
        /// <param name="dto">Dados de registro do usuário.</param>
        /// <param name="isAdmin">Define se o usuário será administrador.</param>
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto, bool isAdmin = false);

        /// <summary>
        /// Realiza login e retorna o token JWT.
        /// </summary>
        Task<AuthResponseDto> LoginAsync(LoginDto dto);

        Task<AuthResponseDto> GetCurrentUserAsync();


        Task ForgotPasswordAsync(ForgotPasswordDto dto);
        Task ResetPasswordAsync(ResetPasswordDto dto);

    }
}
