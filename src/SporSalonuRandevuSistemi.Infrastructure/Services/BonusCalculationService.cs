using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

/// <summary>
/// Service for calculating and managing trainer bonuses (prim).
/// Implements requirements 17.1, 17.2, 17.3, 17.4, 17.5, and 7.4.
/// </summary>
public class BonusCalculationService : IBonusCalculationService
{
    private readonly IBonusRepository _bonusRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IBonusRuleRepository _bonusRuleRepository;
    private readonly ApplicationDbContext _context;

    public BonusCalculationService(
        IBonusRepository bonusRepository,
        IAppointmentRepository appointmentRepository,
        IBonusRuleRepository bonusRuleRepository,
        ApplicationDbContext context)
    {
        _bonusRepository = bonusRepository;
        _appointmentRepository = appointmentRepository;
        _bonusRuleRepository = bonusRuleRepository;
        _context = context;
    }

    /// <summary>
    /// Calculates and creates a bonus for a completed appointment.
    /// Requirement 17.1: Calculates prim when ders is completed with yoklama onayı
    /// Requirement 17.2: Implements percentage-based calculation
    /// Requirement 17.3: Implements fixed-amount calculation
    /// Requirement 17.4: Triggers on 45 minutes duration and yoklama confirmation
    /// Requirement 17.5: Stores prim record with eğitmen, ders, and tutar
    /// Requirement 7.4: Separately tracks fazla mesai on tatil günleri (via IsHolidayWork flag)
    /// Requirement 8.2: Treats official holiday appointments as overtime (fazla mesai)
    /// </summary>
    public async Task<Bonus?> CalculateBonusAsync(int appointmentId)
    {
        // Load appointment with all necessary details
        var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(appointmentId);
        if (appointment == null)
        {
            throw new KeyNotFoundException($"Randevu bulunamadı: {appointmentId}");
        }

        // Requirement 17.4: Check if duration is at least 45 minutes and attendance is confirmed
        if (appointment.DurationMinutes < 45)
        {
            return null; // No bonus for appointments less than 45 minutes
        }

        if (!appointment.AttendanceConfirmed)
        {
            return null; // No bonus if attendance is not confirmed
        }

        // Check if bonus already exists for this appointment
        var existingBonus = await _bonusRepository.GetByAppointmentIdAsync(appointmentId);
        if (existingBonus != null)
        {
            return existingBonus; // Bonus already calculated
        }

        // Get the customer's active package to determine the education package
        var customerPackage = await _context.CustomerPackages
            .Include(cp => cp.EducationPackage)
            .Where(cp => cp.CustomerId == appointment.CustomerId && cp.IsActive)
            .FirstOrDefaultAsync();

        if (customerPackage == null || customerPackage.EducationPackage == null)
        {
            throw new InvalidOperationException("Müşterinin aktif eğitim paketi bulunamadı");
        }

        // Find applicable bonus rule
        // First, try to find a rule specific to this education package
        var bonusRule = await _bonusRuleRepository.GetActiveRuleByPackageIdAsync(customerPackage.EducationPackageId);
        
        // If no package-specific rule, get the default rule (no package specified)
        if (bonusRule == null)
        {
            bonusRule = await _bonusRuleRepository.GetDefaultRuleAsync();
        }

        if (bonusRule == null)
        {
            return null; // No applicable bonus rule found
        }

        // Calculate bonus amount based on calculation type
        decimal bonusAmount;
        decimal hourlyRate = customerPackage.EducationPackage.HourlyRate;

        if (bonusRule.CalculationType == BonusCalculationType.Percentage)
        {
            // Requirement 17.2: Percentage-based calculation
            // Multiply hourly rate by the percentage value
            bonusAmount = hourlyRate * (bonusRule.Value / 100m);
        }
        else if (bonusRule.CalculationType == BonusCalculationType.FixedAmount)
        {
            // Requirement 17.3: Fixed-amount calculation
            bonusAmount = bonusRule.Value;
        }
        else
        {
            throw new InvalidOperationException($"Geçersiz prim hesaplama tipi: {bonusRule.CalculationType}");
        }

        // Requirement 8.2: Apply overtime multiplier for official holiday appointments
        // Official holiday appointments are treated as overtime (fazla mesai) with 1.5x multiplier
        if (appointment.IsOfficialHolidayAppointment)
        {
            bonusAmount *= 1.5m; // Apply 1.5x overtime multiplier for official holidays
        }

        // Requirement 17.5: Store prim record with eğitmen, ders, and tutar
        var bonus = new Bonus
        {
            TenantId = appointment.TenantId,
            TrainerId = appointment.TrainerId,
            AppointmentId = appointmentId,
            BonusRuleId = bonusRule.Id,
            Amount = bonusAmount,
            CalculatedAt = DateTime.UtcNow,
            IsPaid = false
        };

        var created = await _bonusRepository.AddAsync(bonus);
        await _context.SaveChangesAsync();

        // Note: Requirement 7.4 (fazla mesai separate tracking) is handled via the 
        // Appointment.IsHolidayWork flag, which can be used in reporting to separate
        // regular bonuses from overtime bonuses
        // Requirement 8.2: IsOfficialHolidayAppointment flag is used to apply overtime calculation

        return created;
    }

    /// <summary>
    /// Gets all bonuses for a trainer within a date range.
    /// </summary>
    public async Task<IEnumerable<Bonus>> GetTrainerBonusesAsync(int trainerId, DateTime startDate, DateTime endDate)
    {
        return await _bonusRepository.GetTrainerBonusesAsync(trainerId, startDate, endDate);
    }

    /// <summary>
    /// Gets the total bonus amount for a trainer within a date range.
    /// </summary>
    public async Task<decimal> GetTotalBonusAmountAsync(int trainerId, DateTime startDate, DateTime endDate)
    {
        return await _bonusRepository.GetTotalBonusAmountAsync(trainerId, startDate, endDate);
    }

    /// <summary>
    /// Gets all unpaid bonuses for a trainer.
    /// </summary>
    public async Task<IEnumerable<Bonus>> GetUnpaidBonusesAsync(int trainerId)
    {
        return await _bonusRepository.GetUnpaidBonusesAsync(trainerId);
    }

    /// <summary>
    /// Marks a bonus as paid.
    /// Requirement 19.4: Updates ödeme durumu and records payment date
    /// </summary>
    public async Task<bool> MarkBonusAsPaidAsync(int bonusId)
    {
        var bonus = await _bonusRepository.GetByIdAsync(bonusId);
        if (bonus == null)
        {
            return false;
        }

        if (bonus.IsPaid)
        {
            return false; // Already paid
        }

        bonus.IsPaid = true;
        bonus.PaidAt = DateTime.UtcNow;

        await _bonusRepository.UpdateAsync(bonus);
        await _context.SaveChangesAsync();

        return true;
    }
}
