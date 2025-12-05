using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/email-settings")]
[Authorize(Roles = "StudioAdmin")]
public class EmailSettingsController : BaseController
{
    private readonly IEmailSettingsService _emailSettingsService;
    private readonly ILogger<EmailSettingsController> _logger;

    public EmailSettingsController(
        IEmailSettingsService emailSettingsService,
        ILogger<EmailSettingsController> logger)
    {
        _emailSettingsService = emailSettingsService;
        _logger = logger;
    }

    /// <summary>
    /// Get current tenant's email settings
    /// </summary>
    /// <returns>Email settings or null if not configured</returns>
    [HttpGet]
    public async Task<IActionResult> GetSettings()
    {
        try
        {
            var settings = await _emailSettingsService.GetSettingsAsync();
            
            if (settings == null)
            {
                return Ok(new
                {
                    success = true,
                    data = (object?)null,
                    message = "Email ayarları henüz yapılandırılmamış",
                    timestamp = DateTime.UtcNow
                });
            }

            return SuccessResponse(settings);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email ayarları getirme başarısız. TenantId: {TenantId}", CurrentTenantId);
            return ErrorResponse("EMAIL_SETTINGS_GET_FAILED", "Email ayarları getirilemedi", ex.Message);
        }
    }

    /// <summary>
    /// Save or update email settings for current tenant
    /// </summary>
    /// <param name="dto">Email settings to save</param>
    /// <returns>Saved email settings</returns>
    [HttpPost]
    public async Task<IActionResult> SaveSettings([FromBody] SaveEmailSettingsDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    errorCode = "VALIDATION_ERROR",
                    message = "Geçersiz veri",
                    errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage),
                    timestamp = DateTime.UtcNow
                });
            }

            var settings = await _emailSettingsService.SaveSettingsAsync(dto);
            
            _logger.LogInformation("Email ayarları kaydedildi. TenantId: {TenantId}", CurrentTenantId);
            
            return SuccessResponse(new
            {
                settings,
                message = "Email ayarları başarıyla kaydedildi"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email ayarları kaydetme başarısız. TenantId: {TenantId}", CurrentTenantId);
            return ErrorResponse("EMAIL_SETTINGS_SAVE_FAILED", "Email ayarları kaydedilemedi", ex.Message);
        }
    }

    /// <summary>
    /// Send a test email to verify SMTP settings
    /// </summary>
    /// <returns>Success status</returns>
    [HttpPost("test")]
    public async Task<IActionResult> TestConnection()
    {
        try
        {
            var result = await _emailSettingsService.TestConnectionAsync();
            
            if (result)
            {
                _logger.LogInformation("Test email başarıyla gönderildi. TenantId: {TenantId}", CurrentTenantId);
                
                return SuccessResponse(new
                {
                    message = "Test email başarıyla gönderildi. Lütfen gelen kutunuzu kontrol edin."
                });
            }
            else
            {
                return ErrorResponse(
                    "EMAIL_TEST_FAILED",
                    "Test email gönderilemedi. Lütfen ayarlarınızı kontrol edin.",
                    "SMTP bağlantısı başarısız oldu");
            }
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Test email gönderilemedi - ayarlar eksik. TenantId: {TenantId}", CurrentTenantId);
            return ErrorResponse("EMAIL_SETTINGS_NOT_CONFIGURED", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Test email gönderme başarısız. TenantId: {TenantId}", CurrentTenantId);
            return ErrorResponse("EMAIL_TEST_FAILED", "Test email gönderilemedi", ex.Message);
        }
    }

    /// <summary>
    /// Delete email settings for current tenant
    /// </summary>
    /// <returns>Success status</returns>
    [HttpDelete]
    public async Task<IActionResult> DeleteSettings()
    {
        try
        {
            var result = await _emailSettingsService.DeleteSettingsAsync();
            
            if (result)
            {
                _logger.LogInformation("Email ayarları silindi. TenantId: {TenantId}", CurrentTenantId);
                
                return SuccessResponse(new
                {
                    message = "Email ayarları başarıyla silindi"
                });
            }
            else
            {
                return ErrorResponse(
                    "EMAIL_SETTINGS_NOT_FOUND",
                    "Silinecek email ayarları bulunamadı");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email ayarları silme başarısız. TenantId: {TenantId}", CurrentTenantId);
            return ErrorResponse("EMAIL_SETTINGS_DELETE_FAILED", "Email ayarları silinemedi", ex.Message);
        }
    }
}
