using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// DTO for customer reporting with seviye information.
/// Requirements 20.3, 20.4: Display seviye in lists and enable filtering/sorting
/// </summary>
public class CustomerReportDto
{
    public int CustomerId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public CustomerLevel Seviye { get; set; }
    public string SeviyeText => Seviye.ToString();
    public bool IsActive { get; set; }
    public string? ActivePackageName { get; set; }
    public DateTime? PackageStartDate { get; set; }
    public DateTime? PackageEndDate { get; set; }
    public int TotalAppointments { get; set; }
    public int CompletedAppointments { get; set; }
}
