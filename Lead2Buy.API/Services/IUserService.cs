using Lead2Buy.API.Models;

namespace Lead2Buy.API.Services;

public interface IUserService
{
    Task<List<User>> GetAllUsersAsync();
    Task<User?> GetUserByIdAsync(Guid id);
    Task<User?> UpdateUserAsync(Guid id, User updated);
    Task<bool> DeleteUserAsync(Guid id);
    Task<User?> SetAdminAsync(Guid id, bool isAdmin);
}
