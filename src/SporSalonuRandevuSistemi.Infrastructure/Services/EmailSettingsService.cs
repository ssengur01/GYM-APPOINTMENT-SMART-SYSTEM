using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;
using MailKit.Net.Smtp;
using MimeKit;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class EmailSettingsService : IEmailSettingsService
{
    private readonly IEmailSettingsRepository _settingsRepository;
    private readonly IEncryptionService _encryptionService;
    private readonly ITenantService _tenantService;

    public EmailSettingsService(
        IEmailSettingsRepository settingsRepository,
        IEncryptionService encryptionService,
        ITenantService tenantService)
    {
        _settingsRepository = settingsRepository;
        _encryptionService = encryptionService;
        _tenantService = tenantService;
    }

    public async Task<TenantEmailSettingsDto?> GetSettingsAsync()
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        var settings = await _settingsRepository.GetByTenantIdAsync(tenantId);
        
        if (settings == null)
        {
            return null;
        }

        return new TenantEmailSettingsDto
        {
            Id = settings.Id,
            SmtpHost = settings.SmtpHost,
            SmtpPort = settings.SmtpPort,
            UseSsl = settings.UseSsl,
            SenderEmail = settings.SenderEmail,
            SenderName = settings.SenderName,
            IsEnabled = settings.IsEnabled,
            LastTestedAt = settings.LastTestedAt
        };
    }

    public async Task<TenantEmailSettingsDto> SaveSettingsAsync(SaveEmailSettingsDto dto)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        // Validate settings
        ValidateSettings(dto);

        // Encrypt password
        var encryptedPassword = await _encryptionService.EncryptAsync(dto.Password);

        // Check if settings already exist for this tenant
        var existingSettings = await _settingsRepository.GetByTenantIdAsync(tenantId);

        TenantEmailSettings settings;
        
        if (existingSettings != null)
        {
            // Update existing settings
            existingSettings.SmtpHost = dto.SmtpHost;
            existingSettings.SmtpPort = dto.SmtpPort;
            existingSettings.UseSsl = dto.UseSsl;
            existingSettings.SenderEmail = dto.SenderEmail;
            existingSettings.SenderName = dto.SenderName;
            existingSettings.EncryptedPassword = encryptedPassword;
            existingSettings.IsEnabled = true;
            existingSettings.UpdatedAt = DateTime.UtcNow;
            
            settings = await _settingsRepository.UpdateAsync(existingSettings);
        }
        else
        {
            // Create new settings
            settings = new TenantEmailSettings
            {
                TenantId = tenantId,
                SmtpHost = dto.SmtpHost,
                SmtpPort = dto.SmtpPort,
                UseSsl = dto.UseSsl,
                SenderEmail = dto.SenderEmail,
                SenderName = dto.SenderName,
                EncryptedPassword = encryptedPassword,
                IsEnabled = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            
            settings = await _settingsRepository.CreateAsync(settings);
        }

        return new TenantEmailSettingsDto
        {
            Id = settings.Id,
            SmtpHost = settings.SmtpHost,
            SmtpPort = settings.SmtpPort,
            UseSsl = settings.UseSsl,
            SenderEmail = settings.SenderEmail,
            SenderName = settings.SenderName,
            IsEnabled = settings.IsEnabled,
            LastTestedAt = settings.LastTestedAt
        };
    }

    public async Task<bool> TestConnectionAsync()
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        var settings = await _settingsRepository.GetByTenantIdAsync(tenantId);
        if (settings == null)
        {
            throw new InvalidOperationException("Email ayarları bulunamadı. Lütfen önce ayarları kaydedin.");
        }

        try
        {
            // Decrypt password
            var password = await _encryptionService.DecryptAsync(settings.EncryptedPassword);

            // Create test email
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail));
            message.To.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail));
            message.Subject = "Test Email - Bağlantı Testi";
            message.Body = new TextPart("plain")
            {
                Text = "Bu bir test emailidir. Email ayarlarınız başarıyla yapılandırılmıştır."
            };

            // Send test email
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

            // Update LastTestedAt timestamp
            settings.LastTestedAt = DateTime.UtcNow;
            settings.UpdatedAt = DateTime.UtcNow;
            await _settingsRepository.UpdateAsync(settings);

            return true;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Email bağlantı testi başarısız: {ex.Message}", ex);
        }
    }

    public async Task<bool> DeleteSettingsAsync()
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        return await _settingsRepository.DeleteAsync(tenantId);
    }

    private void ValidateSettings(SaveEmailSettingsDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.SmtpHost))
        {
            throw new ArgumentException("SMTP sunucu adresi boş olamaz");
        }

        if (dto.SmtpPort < 1 || dto.SmtpPort > 65535)
        {
            throw new ArgumentException("Port numarası 1-65535 arasında olmalıdır");
        }

        if (string.IsNullOrWhiteSpace(dto.SenderEmail))
        {
            throw new ArgumentException("Gönderici email adresi boş olamaz");
        }

        if (string.IsNullOrWhiteSpace(dto.SenderName))
        {
            throw new ArgumentException("Gönderici adı boş olamaz");
        }

        if (string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new ArgumentException("Email şifresi boş olamaz");
        }
    }
}
