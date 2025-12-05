using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.Interfaces;
using System.Security.Claims;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "E-posta ve şifre gereklidir" });
        }

        var result = await _authenticationService.AuthenticateAsync(request.Email, request.Password);

        if (!result.Success)
        {
            return Unauthorized(new { message = result.ErrorMessage });
        }

        return Ok(new
        {
            token = result.Token,
            user = new
            {
                id = result.UserId,
                email = result.Email,
                role = result.Role,
                tenantId = result.TenantId,
                tenantName = result.TenantName
            }
        });
    }

    [HttpPost("refresh")]
    [Authorize]
    public async Task<IActionResult> RefreshToken()
    {
        try
        {
            // Get current user claims from the token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var emailClaim = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || string.IsNullOrEmpty(emailClaim))
            {
                return Unauthorized(new { message = "Geçersiz token" });
            }

            // Extract the current token from the Authorization header
            var authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return Unauthorized(new { message = "Token bulunamadı" });
            }

            var currentToken = authHeader.Substring("Bearer ".Length).Trim();

            // Validate the current token
            var isValid = await _authenticationService.ValidateTokenAsync(currentToken);
            if (!isValid)
            {
                return Unauthorized(new { message = "Token süresi dolmuş veya geçersiz" });
            }

            // Get principal from token to generate a new one
            var principal = await _authenticationService.GetPrincipalFromTokenAsync(currentToken);
            if (principal == null)
            {
                return Unauthorized(new { message = "Token doğrulanamadı" });
            }

            // Re-authenticate to get a fresh token
            // Note: In a production system, you might want a separate RefreshToken mechanism
            // For now, we'll return the same token info since it's still valid
            var tenantIdClaim = principal.FindFirst("TenantId")?.Value;
            
            if (string.IsNullOrEmpty(tenantIdClaim))
            {
                return Unauthorized(new { message = "Tenant bilgisi bulunamadı" });
            }

            return Ok(new
            {
                message = "Token hala geçerli",
                userId = int.Parse(userIdClaim),
                tenantId = int.Parse(tenantIdClaim)
            });
        }
        catch (Exception)
        {
            return Unauthorized(new { message = "Token yenileme başarısız" });
        }
    }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
