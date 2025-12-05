namespace SporSalonuRandevuSistemi.Application.DTOs;

public class UpdateTenantDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string? TaxNumber { get; set; }
    public string? TaxAddress { get; set; }
    public string? PhoneNumber { get; set; }
}
