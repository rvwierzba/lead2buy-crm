using Lead2Buy.API.DTOs.User;

namespace Lead2Buy.API.Services
{
    public interface IAuthService
    {
        Task<(bool success, string? error)> RegisterAsync(RegisterUserDto dto);

        Task<LoginResponseDto?> LoginAsync(LoginUserDto dto);
    }
}
