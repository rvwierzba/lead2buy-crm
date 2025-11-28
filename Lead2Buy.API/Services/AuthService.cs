using Lead2Buy.API.Data;
using Lead2Buy.API.Dtos.User;
using Lead2Buy.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Lead2Buy.API.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly IEmailService _emailService;

    public AuthService(AppDbContext db, IConfiguration config, IEmailService emailService)
    {
        _db = db;
        _config = config;
        _emailService = emailService;
    }

    public async Task<(bool success, string? error)> RegisterAsync(RegisterUserDto dto)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
            return (false, "O e-mail já está em uso.");

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            IsAdmin = false // novos usuários começam como comuns
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await _emailService.SendWelcomeEmailAsync(user.Email, user.Name);

        return (true, null);
    }

    public async Task<string?> LoginAsync(LoginUserDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;

        return GenerateJwtToken(user);
    }

    /// <summary>
    /// Valida credenciais e retorna o usuário autenticado sem emitir token.
    /// Útil para o AuthController gerar JWT com claims personalizados.
    /// </summary>
    public async Task<UserAuthDto?> ValidateCredentialsAsync(LoginUserDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;

        return new UserAuthDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.IsAdmin ? "Admin" : "User"
        };
    }

    private string GenerateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var secret = _config["JWT_KEY"];
        if (string.IsNullOrEmpty(secret))
            throw new InvalidOperationException("JWT_KEY não configurada.");

        var key = Encoding.UTF8.GetBytes(secret);
        var issuer = _config["JWT_ISSUER"];
        var audience = _config["JWT_AUDIENCE"];

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User")
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature
            )
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
