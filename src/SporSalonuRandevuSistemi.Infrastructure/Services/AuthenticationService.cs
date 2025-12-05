using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

// Internal class for compiled query result
internal class UserLoginInfo
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string? TenantName { get; set; }
}

public class AuthenticationService : IAuthenticationService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    // Compiled query for better performance - query is compiled once and reused
    private static readonly Func<ApplicationDbContext, string, Task<UserLoginInfo?>> GetUserByEmailQuery =
        EF.CompileAsyncQuery((ApplicationDbContext context, string email) =>
            context.Users
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(u => u.Email == email && u.IsActive)
                .Select(u => new UserLoginInfo
                {
                    Id = u.Id,
                    TenantId = u.TenantId,
                    Email = u.Email,
                    Role = u.Role,
                    PasswordHash = u.PasswordHash,
                    TenantName = u.Tenant != null ? u.Tenant.Name : null
                })
                .FirstOrDefault());

    public AuthenticationService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthenticationResult> AuthenticateAsync(string email, string password)
    {
        // Use compiled query for faster execution
        var userInfo = await GetUserByEmailQuery(_context, email);

        if (userInfo == null)
        {
            return new AuthenticationResult
            {
                Success = false,
                ErrorMessage = "Geçersiz e-posta veya şifre"
            };
        }

        // Verify password asynchronously (BCrypt is CPU-intensive, run on thread pool)
        var isPasswordValid = await Task.Run(() => VerifyPassword(password, userInfo.PasswordHash));
        
        if (!isPasswordValid)
        {
            return new AuthenticationResult
            {
                Success = false,
                ErrorMessage = "Geçersiz e-posta veya şifre"
            };
        }

        // Generate JWT token
        var token = GenerateJwtToken(userInfo.Id, userInfo.TenantId, userInfo.Email, userInfo.Role.ToString());

        return new AuthenticationResult
        {
            Success = true,
            Token = token,
            UserId = userInfo.Id,
            TenantId = userInfo.TenantId,
            Email = userInfo.Email,
            Role = userInfo.Role.ToString(),
            TenantName = userInfo.TenantName
        };
    }

    public Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured"));

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);

            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    public Task<ClaimsPrincipal?> GetPrincipalFromTokenAsync(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured"));

            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);

            return Task.FromResult<ClaimsPrincipal?>(principal);
        }
        catch
        {
            return Task.FromResult<ClaimsPrincipal?>(null);
        }
    }

    private string GenerateJwtToken(int userId, int tenantId, string email, string role)
    {
        var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured"));
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim("TenantId", tenantId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            }),
            Expires = DateTime.UtcNow.AddHours(Convert.ToDouble(_configuration["Jwt:ExpirationHours"] ?? "24")),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private bool VerifyPassword(string password, string passwordHash)
    {
        // BCrypt password verification
        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }
}
