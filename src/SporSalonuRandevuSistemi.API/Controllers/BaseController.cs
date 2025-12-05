using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.API.Extensions;
using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Authorize]
public abstract class BaseController : ControllerBase
{
    protected int CurrentUserId => User.GetUserId();
    protected int CurrentTenantId => User.GetTenantId();
    protected string CurrentUserEmail => User.GetEmail();
    protected UserRole CurrentUserRole => User.GetUserRole();

    protected bool IsSuperAdmin => User.IsSuperAdmin();
    protected bool IsStudioAdmin => User.IsStudioAdmin();
    protected bool IsTrainer => User.IsTrainer();
    protected bool IsCustomer => User.IsCustomer();

    protected IActionResult ErrorResponse(string errorCode, string message, object? details = null)
    {
        return BadRequest(new
        {
            success = false,
            errorCode,
            message,
            details,
            timestamp = DateTime.UtcNow
        });
    }

    protected IActionResult UnauthorizedResponse(string message = "Yetkisiz erişim")
    {
        return Unauthorized(new
        {
            success = false,
            errorCode = "UNAUTHORIZED",
            message,
            timestamp = DateTime.UtcNow
        });
    }

    protected IActionResult ForbiddenResponse(string message = "Bu işlem için yetkiniz yok")
    {
        return StatusCode(403, new
        {
            success = false,
            errorCode = "FORBIDDEN",
            message,
            timestamp = DateTime.UtcNow
        });
    }

    protected IActionResult SuccessResponse(object data)
    {
        return Ok(new
        {
            success = true,
            data,
            timestamp = DateTime.UtcNow
        });
    }
}
