using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

/// <summary>
/// Service interface for customer reporting with seviye-based analytics.
/// Requirements 20.3, 20.4
/// </summary>
public interface ICustomerReportingService
{
    /// <summary>
    /// Gets all customers with seviye information for display in lists.
    /// Requirement 20.3: Show seviye information and enable filtering and sorting
    /// </summary>
    Task<List<CustomerReportDto>> GetCustomersWithSeviyeAsync(
        CustomerLevel? seviyeFilter = null,
        bool? activeOnly = null,
        string sortBy = "FullName",
        bool ascending = true);

    /// <summary>
    /// Gets seviye-based analytics for all customers.
    /// Requirement 20.4: Include seviye-based analytics and grouping options
    /// </summary>
    Task<List<SeviyeAnalyticsDto>> GetSeviyeAnalyticsAsync();

    /// <summary>
    /// Gets analytics for a specific seviye.
    /// Requirement 20.4: Seviye-based analytics
    /// </summary>
    Task<SeviyeAnalyticsDto> GetSeviyeAnalyticsBySeviyeAsync(CustomerLevel seviye);

    /// <summary>
    /// Gets customer report by customer ID.
    /// </summary>
    Task<CustomerReportDto?> GetCustomerReportByIdAsync(int customerId);
}
