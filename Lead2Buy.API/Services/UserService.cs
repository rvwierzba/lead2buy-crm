using Lead2Buy.API.Data;
using Lead2Buy.API.Models;
using Lead2Buy.API.DTOs.User;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;

        public UserService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _db.Users.ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await _db.Users.FindAsync(id);
        }

        public async Task<User?> UpdateUserAsync(Guid id, UserUpdateDto updateDto)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return null;

            if (!string.IsNullOrWhiteSpace(updateDto.Name))
                user.Name = updateDto.Name;

            if (!string.IsNullOrWhiteSpace(updateDto.Email))
                user.Email = updateDto.Email;

            if (!string.IsNullOrWhiteSpace(updateDto.Password))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(updateDto.Password);

            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return false;

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<User?> SetAdminAsync(Guid id, bool isAdmin)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return null;

            user.IsAdmin = isAdmin;
            await _db.SaveChangesAsync();
            return user;
        }

        /// <summary>
        /// Cria um novo usuário administrador.
        /// </summary>
        public async Task<User?> CreateAdminAsync(CreateAdminDto dto)
        {
            // Verifica duplicidade de e-mail
            var existing = await _db.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

            if (existing != null)
                throw new InvalidOperationException("Já existe um usuário com este e-mail.");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsAdmin = true,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return user;
        }
    }
}
