using System.Security.Claims;
using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal principal)
    {
        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            throw new UnauthorizedAccessException("Kullanıcı kimliği bulunamadı");
        }
        return userId;
    }

    public static int GetTenantId(this ClaimsPrincipal principal)
    {
        var tenantIdClaim = principal.FindFirst("TenantId");
        if (tenantIdClaim == null || !int.TryParse(tenantIdClaim.Value, out int tenantId))
        {
            throw new UnauthorizedAccessException("Kiracı kimliği bulunamadı");
        }
        return tenantId;
    }

    public static string GetEmail(this ClaimsPrincipal principal)
    {
        var emailClaim = principal.FindFirst(ClaimTypes.Email);
        if (emailClaim == null)
        {
            throw new UnauthorizedAccessException("E-posta bulunamadı");
        }
        return emailClaim.Value;
    }

    public static UserRole GetUserRole(this ClaimsPrincipal principal)
    {
        var roleClaim = principal.FindFirst(ClaimTypes.Role);
        if (roleClaim == null || !Enum.TryParse<UserRole>(roleClaim.Value, out var role))
        {
            throw new UnauthorizedAccessException("Kullanıcı rolü bulunamadı");
        }
        return role;
    }

    public static bool IsSuperAdmin(this ClaimsPrincipal principal)
    {
        return principal.IsInRole(UserRole.SuperAdmin.ToString());
    }

    public static bool IsStudioAdmin(this ClaimsPrincipal principal)
    {
        return principal.IsInRole(UserRole.StudioAdmin.ToString());
    }

    public static bool IsTrainer(this ClaimsPrincipal principal)
    {
        return principal.IsInRole(UserRole.Trainer.ToString());
    }

    public static bool IsCustomer(this ClaimsPrincipal principal)
    {
        return principal.IsInRole(UserRole.Customer.ToString());
    }
}
