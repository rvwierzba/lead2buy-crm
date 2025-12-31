using Lead2Buy.API.Data;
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

        // ============================================================
        // LISTAR USUÁRIOS DA EMPRESA
        // ============================================================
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
                    isActive = u.IsActive
                })
                .ToListAsync();
        }

        // ============================================================
        // ATUALIZAR USUÁRIO
        // ============================================================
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
