using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

/// <summary>
/// Service for customer reporting with seviye-based analytics.
/// Implements requirements 20.3, 20.4
/// </summary>
public class CustomerReportingService : ICustomerReportingService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ApplicationDbContext _context;

    public CustomerReportingService(
        ICustomerRepository customerRepository,
        ApplicationDbContext context)
    {
        _customerRepository = customerRepository;
        _context = context;
    }

    /// <summary>
    /// Gets all customers with seviye information for display in lists.
    /// Requirement 20.3: Show seviye information and enable filtering and sorting
    /// </summary>
    public async Task<List<CustomerReportDto>> GetCustomersWithSeviyeAsync(
        CustomerLevel? seviyeFilter = null,
        bool? activeOnly = null,
        string sortBy = "FullName",
        bool ascending = true)
    {
        var query = _context.Customers
            .Include(c => c.Packages)
                .ThenInclude(p => p.EducationPackage)
            .Include(c => c.Appointments)
            .AsQueryable();

        // Apply seviye filter
        if (seviyeFilter.HasValue)
        {
            query = query.Where(c => c.Level == seviyeFilter.Value);
        }

        // Apply active filter
        if (activeOnly.HasValue)
        {
            query = query.Where(c => c.IsActive == activeOnly.Value);
        }

        var customers = await query.ToListAsync();

        var reportDtos = customers.Select(c => MapToReportDto(c)).ToList();

        // Apply sorting
        reportDtos = sortBy.ToLower() switch
        {
            "fullname" => ascending
                ? reportDtos.OrderBy(c => c.FullName).ToList()
                : reportDtos.OrderByDescending(c => c.FullName).ToList(),
            "seviye" => ascending
                ? reportDtos.OrderBy(c => c.Seviye).ToList()
                : reportDtos.OrderByDescending(c => c.Seviye).ToList(),
            "email" => ascending
                ? reportDtos.OrderBy(c => c.Email).ToList()
                : reportDtos.OrderByDescending(c => c.Email).ToList(),
            "totalappointments" => ascending
                ? reportDtos.OrderBy(c => c.TotalAppointments).ToList()
                : reportDtos.OrderByDescending(c => c.TotalAppointments).ToList(),
            _ => reportDtos.OrderBy(c => c.FullName).ToList()
        };

        return reportDtos;
    }

    /// <summary>
    /// Gets seviye-based analytics for all customers.
    /// Requirement 20.4: Include seviye-based analytics and grouping options
    /// </summary>
    public async Task<List<SeviyeAnalyticsDto>> GetSeviyeAnalyticsAsync()
    {
        var allSeviyeler = Enum.GetValues<CustomerLevel>();
        var analytics = new List<SeviyeAnalyticsDto>();

        foreach (var seviye in allSeviyeler)
        {
            var seviyeAnalytics = await GetSeviyeAnalyticsBySeviyeAsync(seviye);
            analytics.Add(seviyeAnalytics);
        }

        return analytics.OrderBy(a => a.Seviye).ToList();
    }

    /// <summary>
    /// Gets analytics for a specific seviye.
    /// Requirement 20.4: Seviye-based analytics
    /// </summary>
    public async Task<SeviyeAnalyticsDto> GetSeviyeAnalyticsBySeviyeAsync(CustomerLevel seviye)
    {
        var customers = await _context.Customers
            .Include(c => c.Packages)
                .ThenInclude(p => p.EducationPackage)
            .Include(c => c.Appointments)
            .Where(c => c.Level == seviye)
            .ToListAsync();

        var customerReports = customers.Select(c => MapToReportDto(c)).ToList();

        var analytics = new SeviyeAnalyticsDto
        {
            Seviye = seviye,
            TotalCustomers = customers.Count,
            ActiveCustomers = customers.Count(c => c.IsActive),
            InactiveCustomers = customers.Count(c => !c.IsActive),
            CustomersWithActivePackage = customers.Count(c => c.Packages.Any(p => p.IsActive && p.EndDate >= DateTime.UtcNow)),
            TotalAppointments = customers.Sum(c => c.Appointments.Count),
            CompletedAppointments = customers.Sum(c => c.Appointments.Count(a => a.Status == AppointmentStatus.Completed)),
            AverageAppointmentsPerCustomer = customers.Count > 0
                ? (decimal)customers.Sum(c => c.Appointments.Count) / customers.Count
                : 0,
            Customers = customerReports
        };

        return analytics;
    }

    /// <summary>
    /// Gets customer report by customer ID.
    /// </summary>
    public async Task<CustomerReportDto?> GetCustomerReportByIdAsync(int customerId)
    {
        var customer = await _context.Customers
            .Include(c => c.Packages)
                .ThenInclude(p => p.EducationPackage)
            .Include(c => c.Appointments)
            .FirstOrDefaultAsync(c => c.Id == customerId);

        if (customer == null)
        {
            return null;
        }

        return MapToReportDto(customer);
    }

    /// <summary>
    /// Maps a Customer entity to CustomerReportDto.
    /// </summary>
    private CustomerReportDto MapToReportDto(Customer customer)
    {
        var activePackage = customer.Packages
            .FirstOrDefault(p => p.IsActive && p.EndDate >= DateTime.UtcNow);

        return new CustomerReportDto
        {
            CustomerId = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber,
            Seviye = customer.Level,
            IsActive = customer.IsActive,
            ActivePackageName = activePackage?.EducationPackage?.Name,
            PackageStartDate = activePackage?.StartDate,
            PackageEndDate = activePackage?.EndDate,
            TotalAppointments = customer.Appointments.Count,
            CompletedAppointments = customer.Appointments.Count(a => a.Status == AppointmentStatus.Completed)
        };
    }
}
