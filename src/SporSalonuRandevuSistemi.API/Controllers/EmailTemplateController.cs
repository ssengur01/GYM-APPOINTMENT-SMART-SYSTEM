using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/email-template")]
[Authorize(Roles = "StudioAdmin")]
public class EmailTemplateController : BaseController
{
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly ILogger<EmailTemplateController> _logger;

    public EmailTemplateController(
        IEmailTemplateService emailTemplateService,
        ILogger<EmailTemplateController> logger)
    {
        _emailTemplateService = emailTemplateService;
        _logger = logger;
    }

    /// <summary>
    /// Get current tenant's email template
    /// </summary>
    /// <returns>Email template or null if not configured</returns>
    [HttpGet]
    public async Task<IActionResult> GetTemplate()
    {
        try
        {
            var template = await _emailTemplateService.GetTemplateAsync();
            
            if (template == null)
            {
                return Ok(new
                {
                    success = true,
                    data = (object?)null,
                    message = "Email şablonu henüz özelleştirilmemiş",
                    timestamp = DateTime.UtcNow
                });
            }

            return SuccessResponse(template);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email şablonu getirme başarısız. TenantId: {TenantId}", CurrentTenantId);
            return ErrorResponse("EMAIL_TEMPLATE_GET_FAILED", "Email şablonu getirilemedi", ex.Message);
        }
    }

    /// <summary>
    /// Save or update email template for current tenant
    /// </summary>
    /// <param name="dto">Email template to save</param>
    /// <returns>Saved email template</returns>
    [HttpPost]
    public async Task<IActionResult> SaveTemplate([FromBody] SaveEmailTemplateDto dto)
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

            var template = await _emailTemplateService.SaveTemplateAsync(dto);
            
            _logger.LogInformation("Email şablonu kaydedildi. TenantId: {TenantId}", CurrentTenantId);
            
            return SuccessResponse(new
            {
                template,
                message = "Email şablonu başarıyla kaydedildi"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email şablonu kaydetme başarısız. TenantId: {TenantId}", CurrentTenantId);
            return ErrorResponse("EMAIL_TEMPLATE_SAVE_FAILED", "Email şablonu kaydedilemedi", ex.Message);
        }
    }

    /// <summary>
    /// Get default email template
    /// </summary>
    /// <returns>Default email template</returns>
    [HttpGet("default")]
    public async Task<IActionResult> GetDefaultTemplate()
    {
        try
        {
            // We need to access the repository directly to get the default template
            // Since the service doesn't expose this method, we'll need to add it
            // For now, return a hardcoded default template based on the design document
            
            var defaultTemplate = new EmailTemplateDto
            {
                Id = 0,
                Subject = "Randevu Hatırlatma - {{TenantName}}",
                BodyTemplate = @"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <style>
        body { font-family: Arial, sans-serif; line-height: 1.6; color: #333; }
        .container { max-width: 600px; margin: 0 auto; padding: 20px; }
        .header { background-color: #4CAF50; color: white; padding: 20px; text-align: center; }
        .content { padding: 20px; background-color: #f9f9f9; }
        .appointment-details { background-color: white; padding: 15px; margin: 15px 0; border-left: 4px solid #4CAF50; }
        .footer { text-align: center; padding: 20px; font-size: 12px; color: #666; }
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Randevu Hatırlatma</h1>
        </div>
        <div class=""content"">
            <p>Merhaba {{CustomerName}},</p>
            <p>Yarın randevunuz bulunmaktadır. Detaylar aşağıdadır:</p>
            
            <div class=""appointment-details"">
                <p><strong>Tarih ve Saat:</strong> {{AppointmentDate}}</p>
                <p><strong>Eğitmen:</strong> {{TrainerName}}</p>
                <p><strong>Salon:</strong> {{RoomName}}</p>
            </div>
            
            <p>Randevunuza zamanında gelmenizi rica ederiz.</p>
            <p>İyi günler dileriz!</p>
        </div>
        <div class=""footer"">
            <p>{{TenantName}}</p>
            <p>{{TenantEmail}} | {{TenantPhone}}</p>
        </div>
    </div>
</body>
</html>",
                IsDefault = true
            };

            return SuccessResponse(defaultTemplate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Varsayılan email şablonu getirme başarısız");
            return ErrorResponse("DEFAULT_TEMPLATE_GET_FAILED", "Varsayılan email şablonu getirilemedi", ex.Message);
        }
    }

    /// <summary>
    /// Preview rendered email template for a specific appointment
    /// </summary>
    /// <param name="appointmentId">Appointment ID to preview</param>
    /// <returns>Rendered email body</returns>
    [HttpGet("preview/{appointmentId}")]
    public async Task<IActionResult> PreviewTemplate(int appointmentId)
    {
        try
        {
            var renderedBody = await _emailTemplateService.RenderTemplateAsync(appointmentId);
            
            return SuccessResponse(new
            {
                renderedBody,
                appointmentId
            });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Randevu bulunamadı. AppointmentId: {AppointmentId}, TenantId: {TenantId}", 
                appointmentId, CurrentTenantId);
            return ErrorResponse("APPOINTMENT_NOT_FOUND", "Randevu bulunamadı", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Email şablonu önizleme başarısız. AppointmentId: {AppointmentId}, TenantId: {TenantId}", 
                appointmentId, CurrentTenantId);
            return ErrorResponse("TEMPLATE_PREVIEW_FAILED", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email şablonu önizleme başarısız. AppointmentId: {AppointmentId}, TenantId: {TenantId}", 
                appointmentId, CurrentTenantId);
            return ErrorResponse("TEMPLATE_PREVIEW_FAILED", "Email şablonu önizlenemedi", ex.Message);
        }
    }
}
