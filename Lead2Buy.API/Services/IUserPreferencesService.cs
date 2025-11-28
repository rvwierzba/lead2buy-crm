using Lead2Buy.API.DTOs.User;

namespace Lead2Buy.API.Services;

public interface IUserPreferencesService
{
    Task<UserPreferencesDto?> GetAsync(string userId);
    Task SaveAsync(UserPreferencesDto dto);
    Task DeleteAsync(string userId);

}
