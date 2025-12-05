using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MailKit.Net.Smtp;
using MimeKit;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;
using System.Globalization;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IEmailSettingsRepository _settingsRepository;
    private readonly IEmailTemplateRepository _templateRepository;
    private readonly IEncryptionService _encryptionService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IEmailSettingsRepository settingsRepository,
        IEmailTemplateRepository templateRepository,
        IEncryptionService encryptionService,
        ApplicationDbContext context,
        ILogger<EmailService> logger)
    {
        _settingsRepository = settingsRepository;
        _templateRepository = templateRepository;
        _encryptionService = encryptionService;
        _context = context;
        _logger = logger;
    }

    public async Task<bool> SendReminderEmailAsync(EmailReminder reminder)
    {
        try
        {
            // Load appointment with all related entities
            var appointment = await _context.Appointments
                .AsNoTracking()
                .Include(a => a.Customer)
                .Include(a => a.Trainer)
                .Include(a => a.Room)
                .FirstOrDefaultAsync(a => a.Id == reminder.AppointmentId);

            if (appointment == null)
            {
                _logger.LogError($"Appointment not found: {reminder.AppointmentId}");
                return false;
            }

            // Get tenant information
            var tenant = await _context.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == reminder.TenantId);

            if (tenant == null)
            {
                _logger.LogError($"Tenant not found: {reminder.TenantId}");
                return false;
            }

            // Get tenant email settings
            var settings = await _settingsRepository.GetByTenantIdAsync(reminder.TenantId);
            if (settings == null || !settings.IsEnabled)
            {
                _logger.LogWarning($"Email settings not found or disabled for tenant: {reminder.TenantId}");
                return false;
            }

            // Check if customer has email
            if (string.IsNullOrWhiteSpace(appointment.Customer.Email))
            {
                _logger.LogWarning($"Customer email is empty for customer: {appointment.CustomerId}");
                return false;
            }

            // Render email body
            var emailBody = await RenderEmailBodyAsync(appointment.Id, reminder.TenantId);

            // Get template for subject
            var customTemplate = await _templateRepository.GetByTenantIdAsync(reminder.TenantId);
            var template = customTemplate ?? await _templateRepository.GetDefaultTemplateAsync();

            if (template == null)
            {
                _logger.LogError("No email template found");
                return false;
            }

            var subject = ReplacePlaceholders(template.Subject, appointment, tenant);

            // Decrypt password
            var password = await _encryptionService.DecryptAsync(settings.EncryptedPassword);

            // Create email message
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail));
            message.To.Add(new MailboxAddress(
                $"{appointment.Customer.FirstName} {appointment.Customer.LastName}",
                appointment.Customer.Email));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = emailBody
            };
            message.Body = bodyBuilder.ToMessageBody();

            // Send email
            using var client = new SmtpClient();
            
            // Determine the correct SecureSocketOptions based on port and SSL setting
            var secureSocketOptions = settings.UseSsl 
                ? (settings.SmtpPort == 465 
                    ? MailKit.Security.SecureSocketOptions.SslOnConnect 
                    : MailKit.Security.SecureSocketOptions.StartTls)
                : MailKit.Security.SecureSocketOptions.None;
            
            await client.ConnectAsync(settings.SmtpHost, settings.SmtpPort, secureSocketOptions);
            await client.AuthenticateAsync(settings.SenderEmail, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation($"Email sent successfully to {appointment.Customer.Email} for appointment {appointment.Id}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to send email for reminder {reminder.Id}");
            return false;
        }
    }

    public async Task<bool> SendTestEmailAsync(int tenantId, string recipientEmail)
    {
        try
        {
            // Get tenant email settings
            var settings = await _settingsRepository.GetByTenantIdAsync(tenantId);
            if (settings == null)
            {
                _logger.LogError($"Email settings not found for tenant: {tenantId}");
                return false;
            }

            // Decrypt password
            var password = await _encryptionService.DecryptAsync(settings.EncryptedPassword);

            // Create test email
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail));
            message.To.Add(new MailboxAddress(settings.SenderName, recipientEmail));
            message.Subject = "Test Email - Bağlantı Testi";

            var bodyBuilder = new BodyBuilder
            {
                TextBody = "Bu bir test emailidir. Email ayarlarınız başarıyla yapılandırılmıştır."
            };
            message.Body = bodyBuilder.ToMessageBody();

            // Send test email
            using var client = new SmtpClient();
            await client.ConnectAsync(settings.SmtpHost, settings.SmtpPort, settings.UseSsl);
            await client.AuthenticateAsync(settings.SenderEmail, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation($"Test email sent successfully to {recipientEmail}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to send test email to {recipientEmail}");
            return false;
        }
    }

    public async Task<string> RenderEmailBodyAsync(int appointmentId, int tenantId)
    {
        // Get appointment with all related entities
        var appointment = await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Customer)
            .Include(a => a.Trainer)
            .Include(a => a.Room)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
        {
            throw new KeyNotFoundException($"Randevu bulunamadı: {appointmentId}");
        }

        // Get tenant information
        var tenant = await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == tenantId);

        if (tenant == null)
        {
            throw new KeyNotFoundException($"Tenant bulunamadı: {tenantId}");
        }

        // Get template (custom or default)
        var customTemplate = await _templateRepository.GetByTenantIdAsync(tenantId);
        var template = customTemplate ?? await _templateRepository.GetDefaultTemplateAsync();

        if (template == null)
        {
            throw new InvalidOperationException("Email şablonu bulunamadı");
        }

        // Render template with placeholders replaced
        var renderedBody = ReplacePlaceholders(
            template.BodyTemplate,
            appointment,
            tenant);

        return renderedBody;
    }

    private string ReplacePlaceholders(
        string template,
        Appointment appointment,
        Tenant tenant)
    {
        var result = template;

        // Customer information
        var customerName = $"{appointment.Customer.FirstName} {appointment.Customer.LastName}";
        result = result.Replace("{{CustomerName}}", customerName, StringComparison.OrdinalIgnoreCase);

        // Appointment date and time (formatted in Turkish locale)
        var appointmentDate = appointment.DateTime.ToString("dd MMMM yyyy dddd, HH:mm", new CultureInfo("tr-TR"));
        result = result.Replace("{{AppointmentDate}}", appointmentDate, StringComparison.OrdinalIgnoreCase);

        // Trainer information
        var trainerName = $"{appointment.Trainer.FirstName} {appointment.Trainer.LastName}";
        result = result.Replace("{{TrainerName}}", trainerName, StringComparison.OrdinalIgnoreCase);

        // Room information
        result = result.Replace("{{RoomName}}", appointment.Room.Name, StringComparison.OrdinalIgnoreCase);

        // Tenant information
        result = result.Replace("{{TenantName}}", tenant.Name, StringComparison.OrdinalIgnoreCase);
        result = result.Replace("{{TenantEmail}}", tenant.ContactEmail, StringComparison.OrdinalIgnoreCase);
        result = result.Replace("{{TenantPhone}}", tenant.PhoneNumber ?? string.Empty, StringComparison.OrdinalIgnoreCase);

        return result;
    }
}
