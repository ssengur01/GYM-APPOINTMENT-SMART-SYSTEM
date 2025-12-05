namespace SporSalonuRandevuSistemi.Domain.Entities;

public class EmailTemplate
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
