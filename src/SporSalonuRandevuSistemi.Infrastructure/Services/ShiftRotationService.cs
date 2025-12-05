using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;
using System.Diagnostics;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class ShiftRotationService : IShiftRotationService
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IHolidayRepository _holidayRepository;
    private readonly ITenantService _tenantService;
    private readonly ITrainerRepository _trainerRepository;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ShiftRotationService> _logger;

    public ShiftRotationService(
        IShiftRepository shiftRepository,
        IHolidayRepository holidayRepository,
        ITenantService tenantService,
        ITrainerRepository trainerRepository,
        ApplicationDbContext context,
        ILogger<ShiftRotationService> logger)
    {
        _shiftRepository = shiftRepository;
        _holidayRepository = holidayRepository;
        _tenantService = tenantService;
        _trainerRepository = trainerRepository;
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<ShiftAssignment>> GenerateMonthlyRotationAsync(
        int trainerId, 
        int year, 
        int month, 
        bool useRotation = false, 
        int? startingShiftId = null)
    {
        var stopwatch = Stopwatch.StartNew();
        var tenantId = _tenantService.GetCurrentTenantId();

        _logger.LogInformation(
            "Vardiya ataması başlatıldı. TenantId: {TenantId}, TrainerId: {TrainerId}, Year: {Year}, Month: {Month}, UseRotation: {UseRotation}, StartingShiftId: {StartingShiftId}",
            tenantId, trainerId, year, month, useRotation, startingShiftId);

        try
        {
            // Validate tenant (Requirement 8.5)
            if (tenantId == 0)
            {
                _logger.LogError("Vardiya ataması başarısız: Tenant bilgisi eksik");
                throw new InvalidOperationException("Tenant bilgisi gerekli");
            }

            // Validate trainer exists and belongs to tenant (Requirement 8.3)
            var trainer = await _trainerRepository.GetByIdAsync(trainerId);
            if (trainer == null)
            {
                _logger.LogError(
                    "Vardiya ataması başarısız: Eğitmen bulunamadı. TrainerId: {TrainerId}",
                    trainerId);
                throw new InvalidOperationException("Eğitmen bulunamadı");
            }

            // Ensure trainer belongs to the current tenant
            if (trainer.TenantId != tenantId)
            {
                _logger.LogError(
                    "Vardiya ataması başarısız: Eğitmen farklı tenant'a ait. TrainerId: {TrainerId}, TrainerTenantId: {TrainerTenantId}, CurrentTenantId: {CurrentTenantId}",
                    trainerId, trainer.TenantId, tenantId);
                throw new InvalidOperationException("Eğitmen bulunamadı");
            }

            // Get all shift definitions for the tenant, ordered by Id (Requirement 9.1, 9.2)
            var shiftDefinitions = await _shiftRepository.GetAllShiftDefinitionsAsync(tenantId);

            if (!shiftDefinitions.Any())
            {
                _logger.LogError(
                    "Vardiya ataması başarısız: Vardiya tanımı bulunamadı. TenantId: {TenantId}",
                    tenantId);
                throw new InvalidOperationException("Bu tenant için vardiya tanımı bulunmamaktadır");
            }

            _logger.LogDebug(
                "Vardiya tanımları alındı. Count: {ShiftCount}, TenantId: {TenantId}",
                shiftDefinitions.Count, tenantId);

            // Get holidays and Sundays for the month (Requirement 3.1, 3.2, 3.3)
            var holidaysAndSundays = await GetHolidaysAndSundaysAsync(tenantId, year, month);

            _logger.LogDebug(
                "Tatil günleri ve Pazar günleri alındı. Count: {HolidayCount}, Year: {Year}, Month: {Month}",
                holidaysAndSundays.Count, year, month);

            // Delete existing assignments for this trainer and month (Requirement 4.2, 4.3)
            await _shiftRepository.DeleteMonthlyAssignmentsAsync(trainerId, year, month);

            _logger.LogDebug(
                "Mevcut atamalar silindi. TrainerId: {TrainerId}, Year: {Year}, Month: {Month}",
                trainerId, year, month);

            var assignments = new List<ShiftAssignment>();

            if (useRotation)
            {
                // Validate starting shift exists (Requirement 8.4)
                if (!startingShiftId.HasValue)
                {
                    _logger.LogError("Vardiya ataması başarısız: Rotasyon için başlangıç vardiyası seçilmedi");
                    throw new InvalidOperationException("Rotasyon için başlangıç vardiyası seçilmelidir");
                }

                // Validate starting shift exists and belongs to tenant (Requirement 8.4)
                var startingShift = shiftDefinitions.FirstOrDefault(s => s.Id == startingShiftId.Value);
                if (startingShift == null)
                {
                    _logger.LogError(
                        "Vardiya ataması başarısız: Başlangıç vardiyası bulunamadı. StartingShiftId: {StartingShiftId}",
                        startingShiftId.Value);
                    throw new InvalidOperationException("Vardiya tanımı bulunamadı");
                }

                // Ensure starting shift belongs to the current tenant (already filtered by GetAllShiftDefinitionsAsync)
                if (startingShift.TenantId != tenantId)
                {
                    _logger.LogError(
                        "Vardiya ataması başarısız: Başlangıç vardiyası farklı tenant'a ait. StartingShiftId: {StartingShiftId}, ShiftTenantId: {ShiftTenantId}, CurrentTenantId: {CurrentTenantId}",
                        startingShiftId.Value, startingShift.TenantId, tenantId);
                    throw new InvalidOperationException("Vardiya tanımı bulunamadı");
                }

                // Find the index of the starting shift
                var startingIndex = shiftDefinitions.IndexOf(startingShift);

                _logger.LogDebug(
                    "Rotasyon başlatılıyor. StartingShift: {ShiftName} (Id: {ShiftId}), Index: {StartingIndex}",
                    startingShift.Name, startingShift.Id, startingIndex);

                // Generate assignments with rotation
                var daysInMonth = DateTime.DaysInMonth(year, month);
                var skippedDays = 0;
            
                for (int day = 1; day <= daysInMonth; day++)
                {
                    var currentDate = new DateTime(year, month, day);

                    // Skip holidays and Sundays (Requirement 3.1, 3.2, 3.3)
                    if (holidaysAndSundays.Contains(currentDate))
                    {
                        skippedDays++;
                        _logger.LogDebug(
                            "Tatil/Pazar günü atlandı. Date: {Date}, DayOfWeek: {DayOfWeek}",
                            currentDate.ToString("yyyy-MM-dd"), currentDate.DayOfWeek);
                        continue;
                    }

                    // Calculate week number (Monday-based, Requirement 7.1, 7.2, 7.3, 7.4)
                    var weekNumber = GetWeekOfMonth(currentDate);

                    // Get shift for this week using rotation (Requirement 2.1, 2.2, 2.3)
                    var shiftForWeek = GetShiftForWeek(shiftDefinitions, startingIndex, weekNumber);

                    var assignment = new ShiftAssignment
                    {
                        TenantId = tenantId,
                        TrainerId = trainerId,
                        ShiftDefinitionId = shiftForWeek.Id,
                        Date = currentDate,
                        IsHoliday = false,
                        IsOvertimeWork = false
                    };

                    assignments.Add(assignment);
                }

                _logger.LogInformation(
                    "Rotasyon ile atamalar oluşturuldu. TotalDays: {TotalDays}, SkippedDays: {SkippedDays}, AssignmentCount: {AssignmentCount}",
                    daysInMonth, skippedDays, assignments.Count);
            }
            else
            {
                _logger.LogInformation("Rotasyon kullanılmadan atama yapıldı. UseRotation: false");
                // Non-rotation mode: use existing logic or default behavior
                // For now, we'll just return empty assignments when rotation is not enabled
                return assignments;
            }

            // Save all assignments using bulk insert
            if (assignments.Any())
            {
                _logger.LogDebug(
                    "Atamalar veritabanına kaydediliyor. Count: {AssignmentCount}",
                    assignments.Count);

                await _shiftRepository.BulkInsertAssignmentsAsync(assignments);
            
                // Reload assignments with navigation properties and sort by date (Requirement 6.1, 6.2, 6.3, 6.4)
                var startDate = new DateTime(year, month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);
                var reloadedAssignments = await _shiftRepository.GetTrainerShiftsAsync(trainerId, startDate, endDate);

                stopwatch.Stop();
                _logger.LogInformation(
                    "Vardiya ataması başarıyla tamamlandı. TenantId: {TenantId}, TrainerId: {TrainerId}, Year: {Year}, Month: {Month}, AssignmentCount: {AssignmentCount}, Duration: {Duration}ms",
                    tenantId, trainerId, year, month, reloadedAssignments.Count(), stopwatch.ElapsedMilliseconds);
            
                return reloadedAssignments;
            }

            stopwatch.Stop();
            _logger.LogWarning(
                "Vardiya ataması tamamlandı ancak hiç atama oluşturulmadı. TenantId: {TenantId}, TrainerId: {TrainerId}, Year: {Year}, Month: {Month}, Duration: {Duration}ms",
                tenantId, trainerId, year, month, stopwatch.ElapsedMilliseconds);

            return assignments;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex,
                "Vardiya ataması sırasında hata oluştu. TenantId: {TenantId}, TrainerId: {TrainerId}, Year: {Year}, Month: {Month}, Duration: {Duration}ms, Error: {ErrorMessage}",
                tenantId, trainerId, year, month, stopwatch.ElapsedMilliseconds, ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Helper method: Calculate week of month (Monday-based)
    /// Requirement 7.1, 7.2, 7.3, 7.4
    /// </summary>
    private int GetWeekOfMonth(DateTime date)
    {
        // Find the first Monday of the month
        var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
        var firstMonday = firstDayOfMonth;
        
        while (firstMonday.DayOfWeek != DayOfWeek.Monday)
        {
            firstMonday = firstMonday.AddDays(1);
            
            // If we've gone past the month, the first Monday is in the next month
            if (firstMonday.Month != date.Month)
            {
                // In this case, days before the first Monday are considered week 0
                if (date < firstMonday)
                {
                    return 0;
                }
                break;
            }
        }
        
        // Calculate days since first Monday
        var daysSinceFirstMonday = (date - firstMonday).Days;
        
        // If the date is before the first Monday, it's week 0
        if (daysSinceFirstMonday < 0)
        {
            return 0;
        }
        
        // Calculate week number (0-indexed)
        return daysSinceFirstMonday / 7;
    }

    /// <summary>
    /// Helper method: Get shift for a specific week using cyclic rotation
    /// Requirement 2.1, 2.2, 2.3
    /// </summary>
    private ShiftDefinition GetShiftForWeek(
        List<ShiftDefinition> shifts, 
        int startingIndex, 
        int weekNumber)
    {
        // Cyclic rotation: (starting + week) % total shifts
        var shiftIndex = (startingIndex + weekNumber) % shifts.Count;
        return shifts[shiftIndex];
    }

    /// <summary>
    /// Helper method: Get all holidays and Sundays for the month
    /// Requirement 3.1, 3.2, 3.3
    /// </summary>
    private async Task<HashSet<DateTime>> GetHolidaysAndSundaysAsync(int tenantId, int year, int month)
    {
        var holidaysAndSundays = new HashSet<DateTime>();
        
        // Get holidays for the month using the new repository method
        var holidays = await _holidayRepository.GetHolidaysForMonthAsync(tenantId, year, month);
        
        foreach (var holiday in holidays)
        {
            holidaysAndSundays.Add(holiday.Date.Date);
        }
        
        // Add all Sundays in the month
        var daysInMonth = DateTime.DaysInMonth(year, month);
        for (int day = 1; day <= daysInMonth; day++)
        {
            var currentDate = new DateTime(year, month, day);
            if (currentDate.DayOfWeek == DayOfWeek.Sunday)
            {
                holidaysAndSundays.Add(currentDate);
            }
        }
        
        return holidaysAndSundays;
    }

    public List<DateTime> GetWorkingDaysInMonth(int year, int month, List<DateTime> holidays)
    {
        var workingDays = new List<DateTime>();
        var startDate = new DateTime(year, month, 1);
        var daysInMonth = DateTime.DaysInMonth(year, month);

        for (int day = 1; day <= daysInMonth; day++)
        {
            var currentDate = new DateTime(year, month, day);

            // Skip Pazar (Sunday) and holidays
            if (currentDate.DayOfWeek != DayOfWeek.Sunday && 
                !holidays.Any(h => h.Date == currentDate.Date))
            {
                workingDays.Add(currentDate);
            }
        }

        return workingDays;
    }
}
