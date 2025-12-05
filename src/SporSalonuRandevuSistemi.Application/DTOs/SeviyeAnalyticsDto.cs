using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// DTO for seviye-based analytics.
/// Requirement 20.4: Seviye-based analytics and grouping options
/// </summary>
public class SeviyeAnalyticsDto
{
    public CustomerLevel Seviye { get; set; }
    public string SeviyeText => Seviye.ToString();
    public int TotalCustomers { get; set; }
    public int ActiveCustomers { get; set; }
    public int InactiveCustomers { get; set; }
    public int CustomersWithActivePackage { get; set; }
    public int TotalAppointments { get; set; }
    public int CompletedAppointments { get; set; }
    public decimal AverageAppointmentsPerCustomer { get; set; }
    public List<CustomerReportDto> Customers { get; set; } = new();
}
