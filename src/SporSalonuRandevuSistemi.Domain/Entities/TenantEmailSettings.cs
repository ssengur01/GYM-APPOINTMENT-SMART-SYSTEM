namespace SporSalonuRandevuSistemi.Domain.Entities;

public class TenantEmailSettings
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public bool UseSsl { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string EncryptedPassword { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public DateTime? LastTestedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
