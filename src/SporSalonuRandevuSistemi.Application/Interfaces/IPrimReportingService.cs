using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

/// <summary>
/// Service interface for prim (bonus) reporting.
/// Requirements 19.1, 19.2, 19.3, 19.4
/// </summary>
public interface IPrimReportingService
{
    /// <summary>
    /// Gets detailed prim report for a trainer within a date range.
    /// Requirement 19.1: Display eğitmen-based prim summaries with ders detayları
    /// Requirement 19.2: Show ders tarihi, ders tipi, paket bilgisi, hesaplanan prim tutarı, ödeme durumu
    /// </summary>
    Task<List<PrimReportDto>> GetTrainerPrimReportAsync(int trainerId, DateTime startDate, DateTime endDate);

    /// <summary>
    /// Gets monthly prim aggregation for a trainer.
    /// Requirement 19.3: Aggregate all completed dersler for each eğitmen
    /// </summary>
    Task<MonthlyPrimSummaryDto> GetMonthlyPrimSummaryAsync(int trainerId, int year, int month);

    /// <summary>
    /// Gets monthly prim summaries for all trainers.
    /// Requirement 19.3: Monthly aggregation for reporting
    /// </summary>
    Task<List<MonthlyPrimSummaryDto>> GetAllTrainersMonthlyPrimSummaryAsync(int year, int month);

    /// <summary>
    /// Marks a prim as paid and records the payment date.
    /// Requirement 19.4: Update ödeme durumu and record payment date
    /// </summary>
    Task<bool> MarkPrimAsPaidAsync(int bonusId);

    /// <summary>
    /// Marks multiple prims as paid in bulk.
    /// Requirement 19.4: Bulk payment recording
    /// </summary>
    Task<int> MarkMultiplePrimsAsPaidAsync(List<int> bonusIds);
}
