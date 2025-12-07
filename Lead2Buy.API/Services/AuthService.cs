using Lead2Buy.API.Data;
using Lead2Buy.API.DTOs.User;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Lead2Buy.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(AppDbContext db, IConfiguration config, IEmailService emailService, ILogger<AuthService> logger)
        {
            _db = db;
            _config = config;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<(bool success, string? error)> RegisterAsync(RegisterUserDto dto)
        {
            var email = dto.Email.Trim().ToLower();

            if (await _db.Users.AnyAsync(u => u.Email == email))
                return (false, "O e-mail já está em uso.");

            var user = new User
            {
                Name = dto.Name?.Trim(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsAdmin = false
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            try
            {
                await _emailService.SendWelcomeEmailAsync(user.Email, user.Name ?? user.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Falha ao enviar e-mail de boas-vindas para {Email}", user.Email);
            }

            return (true, null);
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginUserDto dto)
        {
            var email = dto.Email.Trim().ToLower();

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return null;

            var valid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!valid)
                return null;

            var token = GenerateJwtToken(user);

            return new LoginResponseDto
            {
                Token = token,
                User = new UserDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    IsAdmin = user.IsAdmin
                    // ⚡ Role não precisa ser setado manualmente, é derivado do IsAdmin
                }
            };
        }

        private string GenerateJwtToken(User user)
        {
            var secret = Environment.GetEnvironmentVariable("JWT_KEY") ?? _config["JWT_KEY"];
            var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? _config["JWT_ISSUER"];
            var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? _config["JWT_AUDIENCE"];

            if (string.IsNullOrWhiteSpace(secret))
                throw new InvalidOperationException("JWT_KEY não configurada.");
            if (string.IsNullOrWhiteSpace(issuer))
                throw new InvalidOperationException("JWT_ISSUER não configurada.");
            if (string.IsNullOrWhiteSpace(audience))
                throw new InvalidOperationException("JWT_AUDIENCE não configurada.");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                // ✅ ClaimTypes.Role é o formato que o ASP.NET reconhece
                new Claim(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User")
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
