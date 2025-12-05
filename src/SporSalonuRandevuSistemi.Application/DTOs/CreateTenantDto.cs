namespace SporSalonuRandevuSistemi.Application.DTOs;

public class CreateTenantDto
{
    public string Name { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string? TaxNumber { get; set; }
    public string? TaxAddress { get; set; }
    public string? PhoneNumber { get; set; }
    public string AdminEmail { get; set; } = string.Empty;
    public string AdminPassword { get; set; } = string.Empty;
    public string AdminFirstName { get; set; } = string.Empty;
    public string AdminLastName { get; set; } = string.Empty;
}
