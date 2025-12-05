using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public class TenantController : BaseController
{
    private readonly ITenantManagementService _tenantManagementService;

    public TenantController(ITenantManagementService tenantManagementService)
    {
        _tenantManagementService = tenantManagementService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTenants()
    {
        try
        {
            var tenants = await _tenantManagementService.GetAllTenantsAsync();
            return Ok(tenants);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Stüdyolar getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("admin-credentials/{id:int}")]
    public async Task<IActionResult> GetAdminCredentials(int id)
    {
        try
        {
            var credentials = await _tenantManagementService.GetAdminCredentialsAsync(id);
            if (credentials == null)
            {
                return NotFound(new { message = "Stüdyo yöneticisi bulunamadı" });
            }

            return Ok(credentials);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Yönetici bilgileri getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTenant(int id)
    {
        try
        {
            var tenant = await _tenantManagementService.GetTenantByIdAsync(id);
            if (tenant == null)
            {
                return NotFound(new { message = "Stüdyo bulunamadı" });
            }

            return Ok(tenant);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Stüdyo getirme başarısız: {ex.Message}" });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateTenant([FromBody] CreateTenantDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Stüdyo adı gereklidir" });
            }

            if (string.IsNullOrWhiteSpace(dto.ContactEmail))
            {
                return BadRequest(new { message = "İletişim e-postası gereklidir" });
            }

            if (string.IsNullOrWhiteSpace(dto.AdminEmail))
            {
                return BadRequest(new { message = "Yönetici e-postası gereklidir" });
            }

            if (string.IsNullOrWhiteSpace(dto.AdminPassword))
            {
                return BadRequest(new { message = "Yönetici şifresi gereklidir" });
            }

            var tenant = await _tenantManagementService.CreateTenantAsync(dto);
            return CreatedAtAction(nameof(GetTenant), new { id = tenant.Id }, tenant);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Stüdyo oluşturma başarısız: {ex.Message}" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTenant(int id, [FromBody] UpdateTenantDto dto)
    {
        try
        {
            if (id != dto.Id)
            {
                return BadRequest(new { message = "ID uyuşmazlığı" });
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Stüdyo adı gereklidir" });
            }

            if (string.IsNullOrWhiteSpace(dto.ContactEmail))
            {
                return BadRequest(new { message = "İletişim e-postası gereklidir" });
            }

            var tenant = await _tenantManagementService.UpdateTenantAsync(dto);
            return Ok(tenant);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Stüdyo güncelleme başarısız: {ex.Message}" });
        }
    }

    [HttpPost("{id}/activate")]
    public async Task<IActionResult> ActivateTenant(int id)
    {
        try
        {
            var result = await _tenantManagementService.ActivateTenantAsync(id);
            if (!result)
            {
                return NotFound(new { message = "Stüdyo bulunamadı" });
            }

            return Ok(new { message = "Stüdyo aktif edildi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Stüdyo aktifleştirme başarısız: {ex.Message}" });
        }
    }

    [HttpPost("{id}/deactivate")]
    public async Task<IActionResult> DeactivateTenant(int id)
    {
        try
        {
            var result = await _tenantManagementService.DeactivateTenantAsync(id);
            if (!result)
            {
                return NotFound(new { message = "Stüdyo bulunamadı" });
            }

            return Ok(new { message = "Stüdyo deaktif edildi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Stüdyo deaktifleştirme başarısız: {ex.Message}" });
        }
    }

    [HttpPost("assign-admin")]
    public async Task<IActionResult> AssignAdmin([FromBody] AssignAdminDto dto)
    {
        try
        {
            if (dto.TenantId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir stüdyo ID'si gereklidir" });
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                return BadRequest(new { message = "E-posta gereklidir" });
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { message = "Şifre gereklidir" });
            }

            var user = await _tenantManagementService.AssignAdminAsync(dto);
            return Ok(new
            {
                message = "Yönetici başarıyla atandı",
                userId = user.Id,
                email = user.Email
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Yönetici atama başarısız: {ex.Message}" });
        }
    }
}
