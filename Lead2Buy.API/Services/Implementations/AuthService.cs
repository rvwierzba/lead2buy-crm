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

        public AuthService(
            AppDbContext db,
            IConfiguration config,
            ICompanyService companies,
            IHttpContextAccessor http)
        {
            _db = db;
            _config = config;
            _companies = companies;
            _http = http;
        }

        // ============================================================
        // REGISTRO
        // ============================================================
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, bool isAdmin = false)
        {
            if (dto.Password != dto.ConfirmPassword)
                throw new Exception("As senhas não coincidem.");

            if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
                throw new Exception("Email já está em uso.");

            var normalized = dto.CompanyName.Trim().ToLowerInvariant();
            var existingCompany = await _db.Companies
                .Include(c => c.Users)
                .FirstOrDefaultAsync(c => c.NormalizedName == normalized);

            var loggedUserId = _http.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            User? loggedUser = null;

            if (loggedUserId != null)
                loggedUser = await _db.Users.FirstOrDefaultAsync(u => u.Id.ToString() == loggedUserId);

            Company company;

            // CADASTRO PÚBLICO
            if (loggedUser == null)
            {
                if (existingCompany == null)
                {
                    company = await _companies.GetOrCreateByNameAsync(dto.CompanyName, dto.Email);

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

            // CADASTRO INTERNO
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
                throw new UnauthorizedAccessException("Credenciais inválidas.");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Credenciais inválidas.");

            return GenerateToken(user);
        }

        // ============================================================
        // USUÁRIO ATUAL (/api/auth/me)
        // ============================================================
        public async Task<AuthResponseDto> GetCurrentUserAsync()
        {
            var userId = _http.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                throw new Exception("Usuário não autenticado.");

            var guid = Guid.Parse(userId);

            var user = await _db.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == guid);

            if (user == null)
                throw new Exception("Usuário não encontrado.");

            return new AuthResponseDto
            {
                Token = null!, // não renova token
                UserId = user.Id,
                CompanyId = user.CompanyId,
                FullName = user.FullName,
                CompanyName = user.CompanyName,
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }

        // ============================================================
        // TOKEN JWT
        // ============================================================
        private AuthResponseDto GenerateToken(User user)
        {
            var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY")
                ?? _config["JWT_KEY"]
                ?? _config["Jwt:Key"]
                ?? "Lead2Buy-Dev-Fallback-Secret-Key-Min-32-Chars!!";
            var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
                ?? _config["JWT_ISSUER"]
                ?? _config["Jwt:Issuer"];
            var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
                ?? _config["JWT_AUDIENCE"]
                ?? _config["Jwt:Audience"];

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


        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return; // não revela se existe ou não

            var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                .Replace("=", "")
                .Replace("+", "")
                .Replace("/", "");

            var reset = new PasswordResetToken
            {
                UserId = user.Id,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };

            _db.PasswordResetTokens.Add(reset);
            await _db.SaveChangesAsync();

            // Aqui você envia o email
            Console.WriteLine($"LINK DE RESET: https://crm.rvwtech.com.br/reset-password?token={token}");
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            if (dto.NewPassword != dto.ConfirmPassword)
                throw new Exception("As senhas não coincidem.");

            var token = await _db.PasswordResetTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == dto.Token && !t.Used);

            if (token == null || token.ExpiresAt < DateTime.UtcNow)
                throw new Exception("Token inválido ou expirado.");

            token.Used = true;

            token.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            await _db.SaveChangesAsync();
        }


        
    }
}
