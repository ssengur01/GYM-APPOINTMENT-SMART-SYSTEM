using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface ICompensationService
{
    /// <summary>
    /// Creates a telafi credit for a missed appointment.
    /// Requirement 15.1: Automatically creates telafi kredisi when müşteri misses a scheduled randevu
    /// Requirement 15.2: Enforces that total telafi credits do not exceed maksimum telafi ders saati
    /// Requirement 15.3: Sets expiration date based on stüdyo rules
    /// </summary>
    Task<CompensationCredit> CreateCompensationCreditAsync(int customerId, int missedAppointmentId);

    /// <summary>
    /// Checks if a customer has available compensation credits.
    /// </summary>
    Task<bool> HasAvailableCompensationCreditAsync(int customerId);

    /// <summary>
    /// Gets all active (unused and not expired) compensation credits for a customer.
    /// </summary>
    Task<IEnumerable<CompensationCreditDto>> GetActiveCreditsAsync(int customerId);

    /// <summary>
    /// Uses a compensation credit for a telafi appointment.
    /// </summary>
    Task UseCompensationCreditAsync(int creditId, int appointmentId);

    /// <summary>
    /// Gets the oldest available compensation credit for a customer.
    /// </summary>
    Task<CompensationCredit?> GetOldestAvailableCreditAsync(int customerId);

    /// <summary>
    /// Validates if customer can receive more compensation credits.
    /// Checks: Total unused credits duration vs maximum allowed hours
    /// Requirement 3.1, 3.2, 3.3: Enforces maximum compensation hours limit
    /// </summary>
    Task<bool> CanCreateCompensationCreditAsync(int customerId, int durationMinutes);

    /// <summary>
    /// Calculates expiration date based on system parameters.
    /// Rules: Weekly (end of week) or Monthly (end of month)
    /// Constraint: Cannot exceed package end date
    /// Requirement 2.5, 6.1, 6.2, 6.3, 6.4: Expiration date calculation
    /// </summary>
    DateTime CalculateExpirationDate(DateTime missedAppointmentDate, DateTime packageEndDate, string expirationType);

    /// <summary>
    /// Gets cancelled appointments report with compensation credit status.
    /// Requirement 7.1: Lists cancelled appointments in a separate section
    /// Requirement 7.2: Shows cancellation details (date, user, customer, trainer, compensation status)
    /// </summary>
    Task<IEnumerable<CancelledAppointmentReportDto>> GetCancelledAppointmentsReportAsync(DateTime? startDate = null, DateTime? endDate = null);

    /// <summary>
    /// Gets compensation credits grouped by status (active, used, expired).
    /// Requirement 7.3: Groups all compensation credits by status
    /// </summary>
    Task<CompensationCreditsGroupedDto> GetCompensationCreditsGroupedAsync(int? customerId = null);

    /// <summary>
    /// Calculates compensation credit statistics.
    /// Requirement 7.4: Shows total compensation credit statistics (created, used, expired)
    /// </summary>
    Task<CompensationStatisticsDto> GetCompensationStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null);
}
