namespace SporSalonuRandevuSistemi.Domain.Entities;

public class Tenant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string? TaxNumber { get; set; }
    public string? TaxAddress { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Compensation settings
    /// <summary>
    /// Maximum compensation hours a customer can accumulate (default: 10 hours)
    /// Requirement 3.2: Maximum telafi saati limiti
    /// </summary>
    public int MaxCompensationHours { get; set; } = 10;
    
    /// <summary>
    /// Compensation credit expiration type: "Weekly" or "Monthly" (default: "Monthly")
    /// Requirement 6.1: Geçerlilik süresi tipi (haftalık/aylık)
    /// </summary>
    public string CompensationExpirationType { get; set; } = "Monthly";
    
    // Navigation properties
    public ICollection<User> Users { get; set; } = new List<User>();
    public TenantEmailSettings? EmailSettings { get; set; }
    public ICollection<EmailTemplate> EmailTemplates { get; set; } = new List<EmailTemplate>();
}
