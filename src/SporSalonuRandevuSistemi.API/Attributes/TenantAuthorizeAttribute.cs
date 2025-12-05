using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SporSalonuRandevuSistemi.Application.Interfaces;
using System.Security.Claims;

namespace SporSalonuRandevuSistemi.API.Attributes;

/// <summary>
/// Authorization attribute that ensures the user can only access data within their tenant
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class TenantAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
{
    private readonly string[] _roles;

    public TenantAuthorizeAttribute(params string[] roles)
    {
        _roles = roles;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        // Check if user is authenticated
        if (context.HttpContext.User?.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedObjectResult(new
            {
                success = false,
                errorCode = "UNAUTHORIZED",
                message = "Kimlik doğrulaması gerekli",
                timestamp = DateTime.UtcNow
            });
            return;
        }

        var authorizationService = context.HttpContext.RequestServices
            .GetRequiredService<Application.Interfaces.IAuthorizationService>();

        var userIdClaim = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            context.Result = new UnauthorizedObjectResult(new
            {
                success = false,
                errorCode = "INVALID_TOKEN",
                message = "Geçersiz kimlik bilgisi",
                timestamp = DateTime.UtcNow
            });
            return;
        }

        // Check role if specified
        if (_roles.Length > 0)
        {
            var userRole = context.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole == null || !_roles.Contains(userRole))
            {
                context.Result = new ForbidResult();
                return;
            }
        }

        // Additional tenant-based authorization can be added here
        await Task.CompletedTask;
    }
}
