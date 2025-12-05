using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IEmailService
{
    Task<bool> SendReminderEmailAsync(EmailReminder reminder);
    Task<bool> SendTestEmailAsync(int tenantId, string recipientEmail);
    Task<string> RenderEmailBodyAsync(int appointmentId, int tenantId);
}
