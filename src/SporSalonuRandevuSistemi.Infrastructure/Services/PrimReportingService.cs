using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

/// <summary>
/// Service for prim (bonus) reporting and payment management.
/// Implements requirements 19.1, 19.2, 19.3, 19.4
/// </summary>
public class PrimReportingService : IPrimReportingService
{
    private readonly IBonusRepository _bonusRepository;
    private readonly ITrainerRepository _trainerRepository;
    private readonly ApplicationDbContext _context;

    public PrimReportingService(
        IBonusRepository bonusRepository,
        ITrainerRepository trainerRepository,
        ApplicationDbContext context)
    {
        _bonusRepository = bonusRepository;
        _trainerRepository = trainerRepository;
        _context = context;
    }

    /// <summary>
    /// Gets detailed prim report for a trainer within a date range.
    /// Requirement 19.1: Display eğitmen-based prim summaries with ders detayları
    /// Requirement 19.2: Show ders tarihi, ders tipi, paket bilgisi, hesaplanan prim tutarı, ödeme durumu
    /// </summary>
    public async Task<List<PrimReportDto>> GetTrainerPrimReportAsync(int trainerId, DateTime startDate, DateTime endDate)
    {
        var bonuses = await _bonusRepository.GetTrainerBonusesAsync(trainerId, startDate, endDate);

        var reportItems = new List<PrimReportDto>();

        foreach (var bonus in bonuses)
        {
            // Load additional details if not already loaded
            if (bonus.Appointment == null)
            {
                await _context.Entry(bonus)
                    .Reference(b => b.Appointment)
                    .Query()
                    .Include(a => a.Customer)
                    .LoadAsync();
            }

            if (bonus.Trainer == null)
            {
                await _context.Entry(bonus).Reference(b => b.Trainer).LoadAsync();
            }

            // Skip if appointment or trainer is still null (shouldn't happen but safety check)
            if (bonus.Appointment == null || bonus.Trainer == null || bonus.Appointment.Customer == null)
            {
                continue;
            }

            // Get customer package info
            var customerPackage = await _context.CustomerPackages
                .Include(cp => cp.EducationPackage)
                .FirstOrDefaultAsync(cp => cp.CustomerId == bonus.Appointment.CustomerId && cp.IsActive);

            // Determine ders tipi based on official holiday and regular holiday work
            string dersTipi;
            if (bonus.Appointment.IsOfficialHolidayAppointment)
            {
                dersTipi = "Resmi Tatil";
            }
            else if (bonus.Appointment.IsHolidayWork)
            {
                dersTipi = "Fazla Mesai";
            }
            else
            {
                dersTipi = "Normal";
            }

            var reportItem = new PrimReportDto
            {
                BonusId = bonus.Id,
                TrainerId = bonus.TrainerId,
                TrainerName = $"{bonus.Trainer.FirstName} {bonus.Trainer.LastName}",
                DersTarihi = bonus.Appointment.DateTime,
                DersTipi = dersTipi,
                IsOfficialHolidayWork = bonus.Appointment.IsOfficialHolidayAppointment,
                PaketBilgisi = customerPackage?.EducationPackage?.Name ?? "Bilinmiyor",
                HesaplananPrimTutari = bonus.Amount,
                OdemeDurumu = bonus.IsPaid,
                OdemeTarihi = bonus.PaidAt,
                MusteriAdi = $"{bonus.Appointment.Customer.FirstName} {bonus.Appointment.Customer.LastName}",
                AppointmentId = bonus.AppointmentId
            };

            reportItems.Add(reportItem);
        }

        return reportItems;
    }

    /// <summary>
    /// Gets monthly prim aggregation for a trainer.
    /// Requirement 19.3: Aggregate all completed dersler for each eğitmen
    /// Includes both appointments with bonuses and completed appointments without bonuses yet.
    /// </summary>
    public async Task<MonthlyPrimSummaryDto> GetMonthlyPrimSummaryAsync(int trainerId, int year, int month)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1);

        var trainer = await _trainerRepository.GetByIdAsync(trainerId);
        if (trainer == null)
        {
            throw new KeyNotFoundException($"Eğitmen bulunamadı: {trainerId}");
        }

        // Get all completed appointments for this trainer in the date range
        Console.WriteLine($"[PRIM QUERY] TrainerId: {trainerId}, StartDate: {startDate:yyyy-MM-dd}, EndDate: {endDate:yyyy-MM-dd}, Status: {(int)Domain.Enums.AppointmentStatus.Completed}");
        
        var completedAppointments = await _context.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Bonus)
            .Where(a => a.TrainerId == trainerId &&
                       a.DateTime >= startDate &&
                       a.DateTime < endDate &&
                       a.Status == Domain.Enums.AppointmentStatus.Completed)
            .ToListAsync();
        
        Console.WriteLine($"[PRIM QUERY] Found {completedAppointments.Count} completed appointments");

        var reportDetails = new List<PrimReportDto>();

        foreach (var appointment in completedAppointments)
        {
            // Get customer package info
            var customerPackage = await _context.CustomerPackages
                .Include(cp => cp.EducationPackage)
                .FirstOrDefaultAsync(cp => cp.CustomerId == appointment.CustomerId && cp.IsActive);

            // Determine ders tipi based on official holiday and regular holiday work
            string dersTipi;
            Console.WriteLine($"[PRIM] Appointment {appointment.Id}: IsOfficial={appointment.IsOfficialHolidayAppointment}, IsHoliday={appointment.IsHolidayWork}");
            
            if (appointment.IsOfficialHolidayAppointment)
            {
                dersTipi = "Resmi Tatil";
            }
            else if (appointment.IsHolidayWork)
            {
                dersTipi = "Fazla Mesai";
            }
            else
            {
                dersTipi = "Normal";
            }
            
            Console.WriteLine($"[PRIM] Appointment {appointment.Id}: DersTipi={dersTipi}");

            var reportItem = new PrimReportDto
            {
                BonusId = appointment.Bonus?.Id ?? 0,
                TrainerId = trainerId,
                TrainerName = $"{trainer.FirstName} {trainer.LastName}",
                DersTarihi = appointment.DateTime,
                DersTipi = dersTipi,
                IsOfficialHolidayWork = appointment.IsOfficialHolidayAppointment,
                PaketBilgisi = customerPackage?.EducationPackage?.Name ?? "Bilinmiyor",
                HesaplananPrimTutari = appointment.Bonus?.Amount ?? 0,
                OdemeDurumu = appointment.Bonus?.IsPaid ?? false,
                OdemeTarihi = appointment.Bonus?.PaidAt,
                MusteriAdi = $"{appointment.Customer.FirstName} {appointment.Customer.LastName}",
                AppointmentId = appointment.Id
            };

            reportDetails.Add(reportItem);
        }

        var summary = new MonthlyPrimSummaryDto
        {
            TrainerId = trainerId,
            TrainerName = $"{trainer.FirstName} {trainer.LastName}",
            Year = year,
            Month = month,
            TotalDersler = reportDetails.Count,
            NormalDersler = reportDetails.Count(r => r.DersTipi == "Normal"),
            FazlaMesaiDersler = reportDetails.Count(r => r.DersTipi == "Fazla Mesai"),
            ResmiTatilDersler = reportDetails.Count(r => r.DersTipi == "Resmi Tatil"),
            TotalPrimAmount = reportDetails.Sum(r => r.HesaplananPrimTutari),
            PaidAmount = reportDetails.Where(r => r.OdemeDurumu).Sum(r => r.HesaplananPrimTutari),
            UnpaidAmount = reportDetails.Where(r => !r.OdemeDurumu).Sum(r => r.HesaplananPrimTutari),
            Details = reportDetails
        };

        Console.WriteLine($"[PRIM REPORTING] Summary for Trainer {trainerId}:");
        Console.WriteLine($"  Total: {summary.TotalDersler}, Normal: {summary.NormalDersler}, Fazla Mesai: {summary.FazlaMesaiDersler}, Resmi Tatil: {summary.ResmiTatilDersler}");
        Console.WriteLine($"  Total Prim: {summary.TotalPrimAmount}");

        return summary;
    }

    /// <summary>
    /// Gets monthly prim summaries for all trainers.
    /// Requirement 19.3: Monthly aggregation for reporting
    /// </summary>
    public async Task<List<MonthlyPrimSummaryDto>> GetAllTrainersMonthlyPrimSummaryAsync(int year, int month)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1);

        Console.WriteLine($"[PRIM ALL TRAINERS] Querying for period: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}");
        Console.WriteLine($"[PRIM ALL TRAINERS] Looking for Status = {(int)Domain.Enums.AppointmentStatus.Completed} (Completed)");

        // First, let's see ALL appointments in this period
        var allAppointments = await _context.Appointments
            .Where(a => a.DateTime >= startDate && a.DateTime < endDate)
            .Select(a => new { a.Id, a.TrainerId, a.DateTime, a.Status })
            .ToListAsync();
        
        Console.WriteLine($"[PRIM ALL TRAINERS] Total appointments in period: {allAppointments.Count}");
        foreach (var apt in allAppointments.Take(10))
        {
            Console.WriteLine($"  Appointment {apt.Id}: Trainer={apt.TrainerId}, Date={apt.DateTime:yyyy-MM-dd}, Status={apt.Status}({(int)apt.Status})");
        }

        // Get all trainers who have COMPLETED appointments in this period
        var trainerIds = await _context.Appointments
            .Where(a => a.DateTime >= startDate && 
                       a.DateTime < endDate && 
                       a.Status == Domain.Enums.AppointmentStatus.Completed)
            .Select(a => a.TrainerId)
            .Distinct()
            .ToListAsync();

        Console.WriteLine($"[PRIM ALL TRAINERS] Found {trainerIds.Count} trainers with completed appointments in {year}-{month:D2}");

        var summaries = new List<MonthlyPrimSummaryDto>();

        foreach (var trainerId in trainerIds)
        {
            var summary = await GetMonthlyPrimSummaryAsync(trainerId, year, month);
            summaries.Add(summary);
        }

        return summaries.OrderBy(s => s.TrainerName).ToList();
    }

    /// <summary>
    /// Marks a prim as paid and records the payment date.
    /// Requirement 19.4: Update ödeme durumu and record payment date
    /// </summary>
    public async Task<bool> MarkPrimAsPaidAsync(int bonusId)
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

    /// <summary>
    /// Marks multiple prims as paid in bulk.
    /// Requirement 19.4: Bulk payment recording
    /// </summary>
    public async Task<int> MarkMultiplePrimsAsPaidAsync(List<int> bonusIds)
    {
        int updatedCount = 0;
        var paymentDate = DateTime.UtcNow;

        foreach (var bonusId in bonusIds)
        {
            var bonus = await _bonusRepository.GetByIdAsync(bonusId);
            if (bonus != null && !bonus.IsPaid)
            {
                bonus.IsPaid = true;
                bonus.PaidAt = paymentDate;
                await _bonusRepository.UpdateAsync(bonus);
                updatedCount++;
            }
        }

        if (updatedCount > 0)
        {
            await _context.SaveChangesAsync();
        }

        return updatedCount;
    }
}
