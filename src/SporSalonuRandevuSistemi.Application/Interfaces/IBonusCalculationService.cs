using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

/// <summary>
/// Service for calculating and managing trainer bonuses (prim).
/// </summary>
public interface IBonusCalculationService
{
    /// <summary>
    /// Calculates and creates a bonus for a completed appointment.
    /// Requirement 17.1: Calculates prim when ders is completed with yoklama onayı
    /// Requirement 17.2: Implements percentage-based calculation
    /// Requirement 17.3: Implements fixed-amount calculation
    /// Requirement 17.4: Triggers on 45 minutes duration and yoklama confirmation
    /// Requirement 17.5: Stores prim record with eğitmen, ders, and tutar
    /// Requirement 7.4: Separately tracks fazla mesai on tatil günleri
    /// </summary>
    /// <param name="appointmentId">The ID of the completed appointment</param>
    /// <returns>The created Bonus entity, or null if no bonus rule applies</returns>
    Task<Bonus?> CalculateBonusAsync(int appointmentId);

    /// <summary>
    /// Gets all bonuses for a trainer within a date range.
    /// </summary>
    Task<IEnumerable<Bonus>> GetTrainerBonusesAsync(int trainerId, DateTime startDate, DateTime endDate);

    /// <summary>
    /// Gets the total bonus amount for a trainer within a date range.
    /// </summary>
    Task<decimal> GetTotalBonusAmountAsync(int trainerId, DateTime startDate, DateTime endDate);

    /// <summary>
    /// Gets all unpaid bonuses for a trainer.
    /// </summary>
    Task<IEnumerable<Bonus>> GetUnpaidBonusesAsync(int trainerId);

    /// <summary>
    /// Marks a bonus as paid.
    /// Requirement 19.4: Updates ödeme durumu and records payment date
    /// </summary>
    Task<bool> MarkBonusAsPaidAsync(int bonusId);
}
