using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/email-reminders")]
[Authorize(Roles = "StudioAdmin")]
public class EmailReminderController : BaseController
{
    private readonly IEmailReminderService _emailReminderService;
    private readonly ILogger<EmailReminderController> _logger;

    public EmailReminderController(
        IEmailReminderService emailReminderService,
        ILogger<EmailReminderController> logger)
    {
        _emailReminderService = emailReminderService;
        _logger = logger;
    }

    /// <summary>
    /// Get reminder history with date range filter
    /// </summary>
    /// <param name="startDate">Start date for filtering (optional, defaults to 30 days ago)</param>
    /// <param name="endDate">End date for filtering (optional, defaults to today)</param>
    /// <returns>List of email reminders</returns>
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            // Default to last 30 days if not specified
            var start = startDate ?? DateTime.UtcNow.AddDays(-30);
            var end = endDate ?? DateTime.UtcNow;

            // Validate date range
            if (start > end)
            {
                return ErrorResponse(
                    "INVALID_DATE_RANGE",
                    "Başlangıç tarihi bitiş tarihinden sonra olamaz");
            }

            var reminders = await _emailReminderService.GetReminderHistoryAsync(start, end);
            
            _logger.LogInformation(
                "Email geçmişi sorgulandı. TenantId: {TenantId}, StartDate: {StartDate}, EndDate: {EndDate}, Count: {Count}",
                CurrentTenantId, start, end, reminders.Count());

            return SuccessResponse(new
            {
                reminders,
                startDate = start,
                endDate = end,
                totalCount = reminders.Count()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email geçmişi getirme başarısız. TenantId: {TenantId}", CurrentTenantId);
            return ErrorResponse("EMAIL_HISTORY_GET_FAILED", "Email geçmişi getirilemedi", ex.Message);
        }
    }

    /// <summary>
    /// Get specific reminder details by ID
    /// </summary>
    /// <param name="id">Email reminder ID</param>
    /// <returns>Email reminder details</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var reminder = await _emailReminderService.GetReminderByIdAsync(id);
            
            if (reminder == null)
            {
                return ErrorResponse(
                    "EMAIL_REMINDER_NOT_FOUND",
                    "Email hatırlatma kaydı bulunamadı");
            }

            _logger.LogInformation(
                "Email hatırlatma detayı getirildi. TenantId: {TenantId}, ReminderId: {ReminderId}",
                CurrentTenantId, id);

            return SuccessResponse(reminder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email hatırlatma detayı getirme başarısız. TenantId: {TenantId}, ReminderId: {ReminderId}",
                CurrentTenantId, id);
            return ErrorResponse("EMAIL_REMINDER_GET_FAILED", "Email hatırlatma detayı getirilemedi", ex.Message);
        }
    }
}
