using Lead2Buy.API.Models;
using Lead2Buy.API.DTOs.User;

namespace Lead2Buy.API.Services
{
    public interface IUserService
    {
        /// <summary>
        /// Lista todos os usuários (apenas Admin).
        /// </summary>
        Task<List<User>> GetAllUsersAsync();

        /// <summary>
        /// Busca usuário por ID.
        /// </summary>
        Task<User?> GetUserByIdAsync(Guid id);

        /// <summary>
        /// Atualiza dados de um usuário.
        /// </summary>
        Task<User?> UpdateUserAsync(Guid id, UserUpdateDto updateDto);

        /// <summary>
        /// Deleta usuário por ID.
        /// </summary>
        Task<bool> DeleteUserAsync(Guid id);

        /// <summary>
        /// Define se o usuário é Admin ou não.
        /// </summary>
        Task<User?> SetAdminAsync(Guid id, bool isAdmin);

        /// <summary>
        /// Cria um novo usuário administrador.
        /// </summary>
        Task<User?> CreateAdminAsync(CreateAdminDto dto);
    }
}
