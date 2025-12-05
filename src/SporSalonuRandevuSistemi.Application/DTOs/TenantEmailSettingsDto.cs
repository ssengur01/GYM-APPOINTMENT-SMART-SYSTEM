namespace SporSalonuRandevuSistemi.Application.DTOs;

public class TenantEmailSettingsDto
{
    public int Id { get; set; }
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public bool UseSsl { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public DateTime? LastTestedAt { get; set; }
}
