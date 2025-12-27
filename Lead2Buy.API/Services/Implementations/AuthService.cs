using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Lead2Buy.API.Data;
using Lead2Buy.API.Domain;
using Lead2Buy.API.DTOs.Auth;
using Lead2Buy.API.Enums;
using Lead2Buy.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Lead2Buy.API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly ICompanyService _companies;

        public AuthService(AppDbContext db, IConfiguration config, ICompanyService companies)
        {
            _db = db;
            _config = config;
            _companies = companies;
        }

        // ============================================================
        // REGISTRO DE USUÁRIO
        // ============================================================
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, bool isAdmin = false)
        {
            if (dto.Password != dto.ConfirmPassword)
                throw new Exception("As senhas não coincidem.");

            if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
                throw new Exception("Email já está em uso.");

            // 1. Criar ou recuperar empresa (case-insensitive)
            var company = await _companies.GetOrCreateByNameAsync(dto.CompanyName, dto.Email);

            // 2. Criar usuário vinculado à empresa
            var user = new User
            {
                FullName = dto.FullName,
                CompanyName = dto.CompanyName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = isAdmin ? UserRole.Admin : UserRole.User,
                CompanyId = company.Id
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return GenerateToken(user);
        }

        // ============================================================
        // LOGIN
        // ============================================================
        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _db.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("Credenciais inválidas.");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Credenciais inválidas.");

            return GenerateToken(user);
        }

        // ============================================================
        // GERAÇÃO DO TOKEN JWT
        // ============================================================
        private AuthResponseDto GenerateToken(User user)
        {
            var jwtKey = _config["JWT_KEY"]!;
            var jwtIssuer = _config["JWT_ISSUER"];
            var jwtAudience = _config["JWT_AUDIENCE"];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim("companyId", user.CompanyId.ToString()),
                new Claim("companyName", user.CompanyName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                UserId = user.Id,
                CompanyId = user.CompanyId,
                FullName = user.FullName,
                CompanyName = user.CompanyName,
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }
    }
}
