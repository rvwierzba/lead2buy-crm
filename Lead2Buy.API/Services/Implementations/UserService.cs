using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.Users;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lead2Buy.API.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;

        public UserService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<UserListDto>> GetUsersByCompanyAsync(Guid companyId)
        {
            return await _db.Users
                .Where(u => u.CompanyId == companyId)
                .Select(u => new UserListDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role.ToString(),
                    isActive = u.IsActive            // ENTIDADE: IsActive → DTO: isActive
                })
                .ToListAsync();
        }

        public async Task CreateUserAsync(Guid companyId, CreateUserDto dto)
        {
            if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
                throw new Exception("Email já está em uso.");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = Enum.Parse<UserRole>(dto.Role),
                CompanyId = companyId,
                IsActive = true                    // ENTIDADE: IsActive
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(Guid companyId, Guid userId, UpdateUserDto dto)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Id == userId && u.CompanyId == companyId);

            if (user == null)
                throw new Exception("Usuário não encontrado.");

            user.FullName = dto.FullName;
            user.Role = Enum.Parse<UserRole>(dto.Role);
            user.IsActive = dto.isActive;        

            await _db.SaveChangesAsync();
        }
    }
}
