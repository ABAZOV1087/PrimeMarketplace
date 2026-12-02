using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PrimeMarketplace.Api.Data;
using PrimeMarketplace.Api.DTO;
using PrimeMarketplace.Api.Models;

namespace PrimeMarketplace.Api.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<(bool Success, string Message, int? UserId)> RegisterAsync(RegisterRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrWhiteSpace(dto.Password))
            return (false, "Логин и пароль не могут быть пустыми", null);

        if (dto.Password != dto.ConfirmPassword)
            return (false, "Пароли не совпадают", null);

        if (await _context.Users.AnyAsync(u => u.Login == dto.Login))
            return (false, "Пользователь с таким логином уже существует", null);

        var user = new User
        {
            Login = dto.Login,
            PasswordHash = ComputeSha256Hash(dto.Password),
            RoleId = 1
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var cart = new Cart { UserId = user.Id };
        _context.Carts.Add(cart);
        await _context.SaveChangesAsync();

        return (true, "Регистрация прошла успешно", user.Id);
    }

    public async Task<(bool Success, string Message, AuthResponseDto? Data)> LoginAsync(LoginRequestDto dto)
    {
        string hash = ComputeSha256Hash(dto.Password);
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Login == dto.Login && u.PasswordHash == hash);

        if (user == null)
            return (false, "Неверный логин или пароль", null);

        string roleName = user.Role?.Name ?? "User";
        string token = GenerateJwtToken(user, roleName);

        return (true, "Успешный вход", new AuthResponseDto(token, user.Id, user.Login, roleName));
    }

    private static string ComputeSha256Hash(string rawData)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes);
    }

    private string GenerateJwtToken(User user, string roleName)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "PrimeMarketplaceSuperSecretKey1234567890"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Login),
            new Claim(ClaimTypes.Role, roleName)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "PrimeMarketplaceApi",
            audience: _configuration["Jwt:Audience"] ?? "PrimeMarketplaceClients",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
