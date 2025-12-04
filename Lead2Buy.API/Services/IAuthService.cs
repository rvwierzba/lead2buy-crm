using Lead2Buy.API.DTOs.User;
using Lead2Buy.API.Models;

namespace Lead2Buy.API.Services
{
    public interface IAuthService
    {
        Task<(bool success, string? error)> RegisterAsync(RegisterUserDto dto);
        Task<User?> ValidateCredentialsAsync(LoginUserDto dto);
        Task<string> LoginAsync(LoginUserDto dto);
    }
}
