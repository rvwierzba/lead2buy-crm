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
        private readonly IHttpContextAccessor _http;

        public AuthService(AppDbContext db, IConfiguration config, ICompanyService companies, IHttpContextAccessor http)
        {
            _db = db;
            _config = config;
            _companies = companies;
            _http = http;
        }

        // ============================================================
        // REGISTRO (PÚBLICO OU INTERNO)
        // ============================================================
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, bool isAdmin = false)
        {
            if (dto.Password != dto.ConfirmPassword)
                throw new Exception("As senhas não coincidem.");

            if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
                throw new Exception("Email já está em uso.");

            // Verifica se existe empresa com esse nome
            var normalized = dto.CompanyName.Trim().ToLowerInvariant();
            var existingCompany = await _db.Companies
                .Include(c => c.Users)
                .FirstOrDefaultAsync(c => c.NormalizedName == normalized);

            // Verifica se existe usuário logado
            var loggedUserId = _http.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            User? loggedUser = null;

            if (loggedUserId != null)
            {
                loggedUser = await _db.Users.FirstOrDefaultAsync(u => u.Id.ToString() == loggedUserId);
            }

            Company company;

            // ============================================================
            // 1. CADASTRO PÚBLICO (SEM USUÁRIO LOGADO)
            // ============================================================
            if (loggedUser == null)
            {
                if (existingCompany == null)
                {
                    // Criar empresa nova
                    company = await _companies.GetOrCreateByNameAsync(dto.CompanyName, dto.Email);

                    // Primeiro usuário da empresa = ADMIN
                    var adminUser = new User
                    {
                        FullName = dto.FullName,
                        CompanyName = dto.CompanyName,
                        Email = dto.Email,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                        Role = UserRole.Admin,
                        CompanyId = company.Id
                    };

                    _db.Users.Add(adminUser);
                    await _db.SaveChangesAsync();

                    return GenerateToken(adminUser);
                }
                else
                {
                    // Empresa já existe → funcionário se cadastrando sozinho
                    var newUser = new User
                    {
                        FullName = dto.FullName,
                        CompanyName = existingCompany.Name,
                        Email = dto.Email,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                        Role = UserRole.User,
                        CompanyId = existingCompany.Id
                    };

                    _db.Users.Add(newUser);
                    await _db.SaveChangesAsync();

                    return GenerateToken(newUser);
                }
            }

            // ============================================================
            // 2. CADASTRO INTERNO (ADMIN LOGADO)
            // ============================================================
            if (loggedUser.Role != UserRole.Admin)
                throw new Exception("Apenas administradores podem criar novos usuários.");

            company = await _db.Companies.FirstAsync(c => c.Id == loggedUser.CompanyId);

            var internalUser = new User
            {
                FullName = dto.FullName,
                CompanyName = company.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = isAdmin ? UserRole.Admin : UserRole.User,
                CompanyId = company.Id
            };

            _db.Users.Add(internalUser);
            await _db.SaveChangesAsync();

            return GenerateToken(internalUser);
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
