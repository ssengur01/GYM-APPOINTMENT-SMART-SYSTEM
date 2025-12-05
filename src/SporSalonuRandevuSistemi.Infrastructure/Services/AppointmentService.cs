using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IAppointmentValidationService _validationService;
    private readonly IHolidayService _holidayService;
    private readonly ITenantService _tenantService;
    private readonly ICompensationService _compensationService;
    private readonly IBonusCalculationService _bonusCalculationService;
    private readonly IEmailReminderService _emailReminderService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AppointmentService> _logger;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        IAppointmentValidationService validationService,
        IHolidayService holidayService,
        ITenantService tenantService,
        ICompensationService compensationService,
        IBonusCalculationService bonusCalculationService,
        IEmailReminderService emailReminderService,
        ApplicationDbContext context,
        ILogger<AppointmentService> logger)
    {
        _appointmentRepository = appointmentRepository;
        _validationService = validationService;
        _holidayService = holidayService;
        _tenantService = tenantService;
        _compensationService = compensationService;
        _bonusCalculationService = bonusCalculationService;
        _emailReminderService = emailReminderService;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new appointment with all validations.
    /// Requirement 10.1: Validates that the eğitmen has an assigned vardiya for the selected date and time
    /// Requirement 10.2: Validates that the salon capacity is not exceeded for that time slot
    /// Requirement 10.3: Validates that the müşteri has an active eğitim paketi assigned
    /// Requirement 10.4: Allows creation on tatil günü and records it as fazla mesai for the eğitmen
    /// Requirement 10.5: Validates that the müşteri's haftalık ders sayısı limit is not exceeded
    /// </summary>
    public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto)
    {
        var tenantId = _tenantService.GetCurrentTenantId();

        // Validate trainer has assigned shift for the date and time (Requirement 10.1)
        var hasShift = await _validationService.ValidateTrainerShiftAsync(dto.TrainerId, dto.DateTime);
        if (!hasShift)
        {
            throw new InvalidOperationException("Eğitmenin bu tarih ve saat için atanmış vardiyası bulunmamaktadır");
        }

        // Validate room capacity (Requirement 10.2)
        var hasCapacity = await _validationService.ValidateRoomCapacityAsync(dto.RoomId, dto.DateTime);
        if (!hasCapacity)
        {
            throw new InvalidOperationException("Salon kapasitesi bu zaman dilimi için dolmuştur");
        }

        // Validate customer has active package (Requirement 10.3)
        var hasPackage = await _validationService.ValidateCustomerPackageAsync(dto.CustomerId);
        if (!hasPackage)
        {
            throw new InvalidOperationException("Müşterinin aktif bir eğitim paketi bulunmamaktadır");
        }

        // Validate package end date
        var isWithinPackageDate = await _validationService.ValidatePackageEndDateAsync(dto.CustomerId, dto.DateTime);
        if (!isWithinPackageDate)
        {
            throw new InvalidOperationException("Randevu tarihi müşterinin paket bitiş tarihini aşmaktadır");
        }

        // Validate weekly limit (Requirement 10.5)
        var withinWeeklyLimit = await _validationService.ValidateWeeklyLimitAsync(dto.CustomerId, dto.DateTime, false);
        if (!withinWeeklyLimit)
        {
            throw new InvalidOperationException("Müşteri bu hafta için ders sayısı limitine ulaşmıştır");
        }

        // Validate lesson day rotation (Requirement 12.1, 12.2)
        Console.WriteLine($"[APPOINTMENT SERVICE] Validating lesson day rotation for Customer: {dto.CustomerId}, Date: {dto.DateTime:yyyy-MM-dd}, Day: {dto.DateTime.DayOfWeek}");
        
        var validLessonDay = await _validationService.ValidateLessonDayRotationAsync(dto.CustomerId, dto.DateTime, false);
        
        Console.WriteLine($"[APPOINTMENT SERVICE] Validation result: {validLessonDay}");
        
        if (!validLessonDay)
        {
            // Get suggested days to provide helpful error message
            var suggestedDays = await _validationService.GetSuggestedLessonDaysAsync(dto.CustomerId, dto.DateTime);
            var dayNames = new Dictionary<DayOfWeek, string>
            {
                { DayOfWeek.Monday, "Pazartesi" },
                { DayOfWeek.Tuesday, "Salı" },
                { DayOfWeek.Wednesday, "Çarşamba" },
                { DayOfWeek.Thursday, "Perşembe" },
                { DayOfWeek.Friday, "Cuma" },
                { DayOfWeek.Saturday, "Cumartesi" },
                { DayOfWeek.Sunday, "Pazar" }
            };
            
            var suggestedDayNames = string.Join(", ", suggestedDays.Select(d => dayNames[d]));
            var errorMessage = $"Randevu günü müşterinin haftalık ders günü rotasyonuna uygun değildir. İzin verilen günler: {suggestedDayNames}";
            
            Console.WriteLine($"[APPOINTMENT SERVICE] THROWING ERROR: {errorMessage}");
            throw new InvalidOperationException(errorMessage);
        }
        
        Console.WriteLine($"[APPOINTMENT SERVICE] Lesson day rotation validation PASSED");

        // Check if the date is a holiday (Requirement 10.4 and 7.2)
        var isHoliday = await _holidayService.IsHolidayAsync(dto.DateTime.Date);
        
        // Check if the date is an official holiday (Requirement 4.4, 4.5, 8.1)
        // Official holidays allow appointments to be created (unlike regular holidays)
        var holiday = await _context.Holidays
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Date.Date == dto.DateTime.Date && h.TenantId == tenantId);
        
        var isOfficialHoliday = holiday?.IsOfficial ?? false;

        // Create the appointment
        // Logic: If it's an official holiday, only mark IsOfficialHolidayAppointment as true
        // If it's a regular holiday (not official), mark IsHolidayWork as true
        var appointment = new Appointment
        {
            TenantId = tenantId,
            CustomerId = dto.CustomerId,
            TrainerId = dto.TrainerId,
            RoomId = dto.RoomId,
            DateTime = dto.DateTime,
            DurationMinutes = dto.DurationMinutes,
            Status = AppointmentStatus.Scheduled,
            IsCompensation = false,
            IsHolidayWork = isHoliday && !isOfficialHoliday, // Mark as fazla mesai only if regular holiday (not official)
            IsOfficialHolidayAppointment = isOfficialHoliday, // Mark as official holiday appointment (Requirement 4.5, 8.1)
            AttendanceConfirmed = false,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _appointmentRepository.AddAsync(appointment);
        await _context.SaveChangesAsync();

        // Email sistemi geçici olarak devre dışı (müşteri talebi)
        // Requirement 1.1: Create email reminder for the appointment
        // Handle errors gracefully - log but don't fail appointment creation
        // try
        // {
        //     await _emailReminderService.CreateReminderForAppointmentAsync(created.Id);
        // }
        // catch (Exception ex)
        // {
        //     _logger.LogError(ex, "Failed to create email reminder for appointment {AppointmentId}", created.Id);
        // }

        return await MapToDtoAsync(created);
    }

    /// <summary>
    /// Gets an appointment by ID with details.
    /// Automatically updates past scheduled appointments to Completed status.
    /// </summary>
    public async Task<AppointmentDto?> GetAppointmentByIdAsync(int id)
    {
        var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(id);
        if (appointment == null)
        {
            return null;
        }

        // Auto-update past scheduled appointments to Completed
        var now = DateTime.UtcNow;
        if (appointment.Status == AppointmentStatus.Scheduled && 
            appointment.DateTime.AddMinutes(appointment.DurationMinutes) < now)
        {
            appointment.Status = AppointmentStatus.Completed;
            appointment.AttendanceConfirmed = true;
            appointment.AttendanceConfirmedAt = now;
            await _appointmentRepository.UpdateAsync(appointment);
            await _context.SaveChangesAsync();
        }

        return await MapToDtoAsync(appointment);
    }

    /// <summary>
    /// Gets appointments within a date range.
    /// Automatically updates past scheduled appointments to Completed status.
    /// </summary>
    public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var appointments = await _appointmentRepository.GetAppointmentsByDateRangeAsync(startDate, endDate);
        var dtos = new List<AppointmentDto>();
        var now = DateTime.UtcNow;
        var hasChanges = false;

        foreach (var appointment in appointments)
        {
            // Auto-update past scheduled appointments to Completed
            if (appointment.Status == AppointmentStatus.Scheduled && 
                appointment.DateTime.AddMinutes(appointment.DurationMinutes) < now)
            {
                appointment.Status = AppointmentStatus.Completed;
                appointment.AttendanceConfirmed = true;
                appointment.AttendanceConfirmedAt = now;
                await _appointmentRepository.UpdateAsync(appointment);
                hasChanges = true;
            }

            dtos.Add(await MapToDtoAsync(appointment));
        }

        if (hasChanges)
        {
            await _context.SaveChangesAsync();
        }

        return dtos;
    }

    /// <summary>
    /// Cancels an appointment and creates compensation credit.
    /// Requirement 2.1: WHEN stüdyo yöneticisi "İptal Et" butonuna tıklar THEN sistem onay dialogu göstermelidir
    /// Requirement 2.2: WHEN yönetici iptal işlemini onaylar THEN sistem randevu durumunu "İptal Edildi" olarak güncellemelidir
    /// Requirement 2.3: WHEN randevu iptal edilir THEN sistem müşteri için otomatik olarak bir telafi kredisi oluşturmalıdır
    /// Requirement 2.4: WHEN telafi kredisi oluşturulur THEN sistem kredi kaydına randevu bilgilerini (tarih, saat, eğitmen, salon) referans olarak eklemelidir
    /// </summary>
    public async Task<CancelAppointmentResultDto> CancelAppointmentAsync(int appointmentId)
    {
        // Start a transaction to ensure atomicity (cancel + create credit)
        using var transaction = await _context.Database.BeginTransactionAsync();
        
        try
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null)
            {
                throw new InvalidOperationException("Randevu bulunamadı");
            }

            // Validation: Prevent cancelling already cancelled appointments
            if (appointment.Status == AppointmentStatus.Cancelled)
            {
                throw new InvalidOperationException("Bu randevu zaten iptal edilmiş");
            }

            // Validation: Prevent cancelling completed appointments
            if (appointment.Status == AppointmentStatus.Completed)
            {
                throw new InvalidOperationException("Tamamlanmış randevu iptal edilemez");
            }

            // Requirement 2.2: Update appointment status to Cancelled
            appointment.Status = AppointmentStatus.Cancelled;
            await _appointmentRepository.UpdateAsync(appointment);
            await _context.SaveChangesAsync();

            // Requirement 2.3, 2.4: Create compensation credit with proper error handling
            // The compensation credit will automatically include appointment reference (date, time, trainer, room)
            CompensationCreditDto? compensationCreditDto = null;
            try
            {
                var compensationCredit = await _compensationService.CreateCompensationCreditAsync(appointment.CustomerId, appointmentId);
                
                // Get the credit details to return in the result
                var credits = await _compensationService.GetActiveCreditsAsync(appointment.CustomerId);
                compensationCreditDto = credits.FirstOrDefault(c => c.MissedAppointmentId == appointmentId);
            }
            catch (InvalidOperationException ex)
            {
                // If compensation credit creation fails (e.g., max limit reached),
                // we still cancel the appointment but rollback the transaction
                await transaction.RollbackAsync();
                throw new InvalidOperationException($"Randevu iptal edilemedi: {ex.Message}");
            }

            // Commit transaction - both cancel and credit creation succeeded
            await transaction.CommitAsync();
            
            // Email sistemi geçici olarak devre dışı (müşteri talebi)
            // Requirement 1.5: Cancel email reminder for the appointment
            // Handle errors gracefully - log but don't fail appointment cancellation
            // try
            // {
            //     await _emailReminderService.CancelReminderForAppointmentAsync(appointmentId);
            // }
            // catch (Exception ex)
            // {
            //     _logger.LogError(ex, "Failed to cancel email reminder for appointment {AppointmentId}", appointmentId);
            // }
            
            return new CancelAppointmentResultDto
            {
                Success = true,
                Message = "Randevu başarıyla iptal edildi ve telafi kredisi oluşturuldu",
                CompensationCredit = compensationCreditDto
            };
        }
        catch
        {
            // Rollback on any error
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Confirms attendance for an appointment.
    /// This triggers bonus calculation if duration >= 45 minutes (Requirement 17.4).
    /// </summary>
    public async Task<bool> ConfirmAttendanceAsync(int appointmentId)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
        if (appointment == null)
        {
            return false;
        }

        if (appointment.AttendanceConfirmed)
        {
            return false; // Already confirmed
        }

        if (appointment.Status != AppointmentStatus.Scheduled)
        {
            throw new InvalidOperationException("Sadece planlanmış randevular için yoklama onayı yapılabilir");
        }

        appointment.AttendanceConfirmed = true;
        appointment.AttendanceConfirmedAt = DateTime.UtcNow;
        appointment.Status = AppointmentStatus.Completed;

        await _appointmentRepository.UpdateAsync(appointment);
        await _context.SaveChangesAsync();

        // Requirement 17.1, 17.4: Trigger prim calculation on attendance confirmation
        // WHEN a ders duration reaches 45 minutes and yoklama is confirmed 
        // THEN the System SHALL trigger prim calculation
        try
        {
            await _bonusCalculationService.CalculateBonusAsync(appointmentId);
        }
        catch (Exception ex)
        {
            // Log the error but don't fail the attendance confirmation
            // In a production system, this should be logged properly
            Console.WriteLine($"Prim hesaplama hatası: {ex.Message}");
        }

        return true;
    }

    /// <summary>
    /// Creates a telafi (compensation) appointment using a compensation credit.
    /// Requirement 5.1: WHEN yönetici telafi kredisi ile randevu oluşturur THEN sistem haftalık ders limiti kontrolünü atlayarak randevu oluşturmalıdır
    /// Requirement 5.2: WHEN telafi randevusu oluşturulur THEN sistem randevuyu "Telafi Randevusu" olarak işaretlemelidir
    /// Requirement 5.3: WHEN telafi randevusu oluşturulur THEN sistem tüm diğer validasyon kurallarını (eğitmen müsaitliği, salon kapasitesi, paket bitiş tarihi) kontrol etmelidir
    /// Requirement 5.5: WHEN telafi randevusu başarıyla oluşturulur THEN sistem ilgili telafi kredisini "Kullanıldı" olarak işaretlemelidir
    /// </summary>
    public async Task<AppointmentDto> CreateCompensationAppointmentAsync(CreateAppointmentDto dto)
    {
        var tenantId = _tenantService.GetCurrentTenantId();

        // Validate that the customer has available compensation credit
        var hasCredit = await _compensationService.HasAvailableCompensationCreditAsync(dto.CustomerId);
        if (!hasCredit)
        {
            throw new InvalidOperationException("Müşterinin kullanılabilir telafi kredisi bulunmamaktadır");
        }

        // Requirement 5.3: Apply all standard validation rules (trainer availability, room capacity, package end date)
        
        // Validate trainer has assigned shift for the date and time
        var hasShift = await _validationService.ValidateTrainerShiftAsync(dto.TrainerId, dto.DateTime);
        if (!hasShift)
        {
            throw new InvalidOperationException("Eğitmenin bu tarih ve saat için atanmış vardiyası bulunmamaktadır");
        }

        // Validate room capacity
        var hasCapacity = await _validationService.ValidateRoomCapacityAsync(dto.RoomId, dto.DateTime);
        if (!hasCapacity)
        {
            throw new InvalidOperationException("Salon kapasitesi bu zaman dilimi için dolmuştur");
        }

        // Validate customer has active package
        var hasPackage = await _validationService.ValidateCustomerPackageAsync(dto.CustomerId);
        if (!hasPackage)
        {
            throw new InvalidOperationException("Müşterinin aktif bir eğitim paketi bulunmamaktadır");
        }

        // Validate package end date
        var isWithinPackageDate = await _validationService.ValidatePackageEndDateAsync(dto.CustomerId, dto.DateTime);
        if (!isWithinPackageDate)
        {
            throw new InvalidOperationException("Randevu tarihi müşterinin paket bitiş tarihini aşmaktadır");
        }

        // Requirement 5.1: Bypass weekly limit check for compensation appointments
        // Call validation with isCompensation=true to explicitly bypass weekly limit
        var withinWeeklyLimit = await _validationService.ValidateWeeklyLimitAsync(dto.CustomerId, dto.DateTime, isCompensation: true);
        if (!withinWeeklyLimit)
        {
            // This should never happen since isCompensation=true bypasses the check, but included for completeness
            throw new InvalidOperationException("Müşteri bu hafta için ders sayısı limitine ulaşmıştır");
        }

        // Bypass lesson day rotation check for compensation appointments
        var validLessonDay = await _validationService.ValidateLessonDayRotationAsync(dto.CustomerId, dto.DateTime, isCompensation: true);
        if (!validLessonDay)
        {
            // This should never happen since isCompensation=true bypasses the check, but included for completeness
            throw new InvalidOperationException("Randevu günü müşterinin haftalık ders günü rotasyonuna uygun değildir");
        }

        // Check if the date is a holiday
        var isHoliday = await _holidayService.IsHolidayAsync(dto.DateTime.Date);
        
        // Check if the date is an official holiday (Requirement 4.4, 4.5, 8.1)
        var holiday = await _context.Holidays
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Date.Date == dto.DateTime.Date && h.TenantId == tenantId);
        
        var isOfficialHoliday = holiday?.IsOfficial ?? false;

        // Get the oldest available compensation credit
        var credit = await _compensationService.GetOldestAvailableCreditAsync(dto.CustomerId);
        if (credit == null)
        {
            throw new InvalidOperationException("Müşterinin kullanılabilir telafi kredisi bulunamadı");
        }

        // Requirement 5.2: Create the telafi appointment and mark it with IsCompensation = true
        // Logic: If it's an official holiday, only mark IsOfficialHolidayAppointment as true
        // If it's a regular holiday (not official), mark IsHolidayWork as true
        var appointment = new Appointment
        {
            TenantId = tenantId,
            CustomerId = dto.CustomerId,
            TrainerId = dto.TrainerId,
            RoomId = dto.RoomId,
            DateTime = dto.DateTime,
            DurationMinutes = dto.DurationMinutes,
            Status = AppointmentStatus.Scheduled,
            IsCompensation = true, // Mark as compensation appointment (Requirement 5.2)
            CompensationCreditId = credit.Id, // Link to compensation credit
            IsHolidayWork = isHoliday && !isOfficialHoliday, // Mark as fazla mesai only if regular holiday (not official)
            IsOfficialHolidayAppointment = isOfficialHoliday, // Mark as official holiday appointment (Requirement 4.5, 8.1)
            AttendanceConfirmed = false,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _appointmentRepository.AddAsync(appointment);
        
        // Requirement 5.5: Use the compensation credit (marks as used and links appointment)
        await _compensationService.UseCompensationCreditAsync(credit.Id, created.Id);
        
        await _context.SaveChangesAsync();

        // Email sistemi geçici olarak devre dışı (müşteri talebi)
        // Requirement 1.1: Create email reminder for compensation appointments
        // Handle errors gracefully - log but don't fail appointment creation
        // try
        // {
        //     await _emailReminderService.CreateReminderForAppointmentAsync(created.Id);
        // }
        // catch (Exception ex)
        // {
        //     _logger.LogError(ex, "Failed to create email reminder for compensation appointment {AppointmentId}", created.Id);
        // }

        return await MapToDtoAsync(created);
    }

    /// <summary>
    /// Marks an appointment as NoShow and creates a compensation credit.
    /// Requirement 15.1: WHEN a müşteri misses a scheduled randevu THEN the System SHALL automatically create a telafi kredisi
    /// </summary>
    public async Task<bool> MarkAsNoShowAsync(int appointmentId)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
        if (appointment == null)
        {
            return false;
        }

        if (appointment.Status != AppointmentStatus.Scheduled)
        {
            throw new InvalidOperationException("Sadece planlanmış randevular için devamsızlık işaretlenebilir");
        }

        // Mark as NoShow
        appointment.Status = AppointmentStatus.NoShow;
        await _appointmentRepository.UpdateAsync(appointment);

        // Automatically create compensation credit (Requirement 15.1)
        try
        {
            await _compensationService.CreateCompensationCreditAsync(appointment.CustomerId, appointmentId);
        }
        catch (InvalidOperationException ex)
        {
            // If compensation credit creation fails (e.g., max limit reached), 
            // we still mark the appointment as NoShow but log the error
            // In a production system, this should be logged properly
            Console.WriteLine($"Telafi kredisi oluşturulamadı: {ex.Message}");
        }

        await _context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Maps an Appointment entity to AppointmentDto.
    /// </summary>
    public async Task<int> GetRemainingWeeklyLessonsAsync(int customerId)
    {
        // Get start of current week (Monday)
        var today = DateTime.Today;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
        var endOfWeek = startOfWeek.AddDays(7);

        // Optimized: Use query projection to get only required fields in a single query
        var packageInfo = await _context.Customers
            .AsNoTracking()
            .Where(c => c.Id == customerId)
            .SelectMany(c => c.Packages)
            .Where(p => p.IsActive && p.EndDate >= DateTime.UtcNow)
            .Select(p => new
            {
                p.EducationPackageId
            })
            .FirstOrDefaultAsync();

        if (packageInfo == null)
        {
            return 0;
        }

        // Get weekly lesson count from package
        var weeklyLimit = await _context.EducationPackages
            .AsNoTracking()
            .Where(ep => ep.Id == packageInfo.EducationPackageId)
            .Select(ep => ep.WeeklyLessonCount)
            .FirstOrDefaultAsync();

        // Count appointments this week (excluding compensation appointments)
        var appointmentsThisWeek = await _context.Appointments
            .AsNoTracking()
            .Where(a => a.CustomerId == customerId &&
                       a.DateTime >= startOfWeek &&
                       a.DateTime < endOfWeek &&
                       a.Status == AppointmentStatus.Scheduled &&
                       !a.IsCompensation)
            .CountAsync();

        return Math.Max(0, weeklyLimit - appointmentsThisWeek);
    }

    public async Task<List<TrainerAvailabilityDto>> GetTrainerAvailabilityAsync(DateTime dateTime)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        
        // Optimized: Use single batch query to get all trainers with their shift assignments and appointment counts
        var trainerData = await _context.Trainers
            .AsNoTracking()
            .Where(t => t.TenantId == tenantId && t.IsActive)
            .Select(t => new
            {
                t.Id,
                t.FirstName,
                t.LastName,
                ShiftAssignment = _context.ShiftAssignments
                    .Where(sa => sa.TrainerId == t.Id && sa.Date.Date == dateTime.Date)
                    .Select(sa => new
                    {
                        sa.ShiftDefinition.Name
                    })
                    .FirstOrDefault(),
                OccupancyCount = _context.Appointments
                    .Count(a => a.TrainerId == t.Id &&
                               a.DateTime.Date == dateTime.Date &&
                               a.DateTime.Hour == dateTime.Hour &&
                               a.Status == AppointmentStatus.Scheduled)
            })
            .ToListAsync();

        var result = new List<TrainerAvailabilityDto>();

        foreach (var trainer in trainerData)
        {
            var hasShift = trainer.ShiftAssignment != null;
            var shiftName = trainer.ShiftAssignment?.Name;
            var occupancyCount = trainer.OccupancyCount;
            // Trainer is available if they have a shift assignment
            // Multiple appointments at the same time are allowed (limited by room capacity, not trainer)
            var isAvailable = hasShift;

            result.Add(new TrainerAvailabilityDto
            {
                TrainerId = trainer.Id,
                TrainerName = $"{trainer.FirstName} {trainer.LastName}",
                IsAvailable = isAvailable,
                HasShiftAssignment = hasShift,
                CurrentOccupancyCount = occupancyCount,
                DateTime = dateTime,
                ShiftName = shiftName,
                Reason = !hasShift ? "Vardiya ataması yok" : occupancyCount > 0 ? "Meşgul" : null
            });
        }

        return result;
    }

    private async Task<AppointmentDto> MapToDtoAsync(Appointment entity)
    {
        // Optimized: Always use repository method with includes to ensure related entities are loaded
        entity = await _appointmentRepository.GetByIdWithDetailsAsync(entity.Id) ?? entity;

        return new AppointmentDto
        {
            Id = entity.Id,
            TenantId = entity.TenantId,
            CustomerId = entity.CustomerId,
            TrainerId = entity.TrainerId,
            RoomId = entity.RoomId,
            DateTime = entity.DateTime,
            DurationMinutes = entity.DurationMinutes,
            Status = entity.Status,
            IsCompensation = entity.IsCompensation,
            CompensationCreditId = entity.CompensationCreditId,
            IsHolidayWork = entity.IsHolidayWork,
            IsOfficialHolidayAppointment = entity.IsOfficialHolidayAppointment,
            AttendanceConfirmed = entity.AttendanceConfirmed,
            AttendanceConfirmedAt = entity.AttendanceConfirmedAt,
            CreatedAt = entity.CreatedAt,
            CustomerName = entity.Customer != null ? $"{entity.Customer.FirstName} {entity.Customer.LastName}" : null,
            TrainerName = entity.Trainer != null ? $"{entity.Trainer.FirstName} {entity.Trainer.LastName}" : null,
            RoomName = entity.Room?.Name
        };
    }
}
