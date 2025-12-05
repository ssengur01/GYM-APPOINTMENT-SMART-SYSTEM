using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class CompensationService : ICompensationService
{
    private readonly ICompensationRepository _compensationRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ITenantService _tenantService;
    private readonly ApplicationDbContext _context;
    private readonly IEducationPackageService _educationPackageService;

    public CompensationService(
        ICompensationRepository compensationRepository,
        IAppointmentRepository appointmentRepository,
        ITenantService tenantService,
        ApplicationDbContext context,
        IEducationPackageService educationPackageService)
    {
        _compensationRepository = compensationRepository;
        _appointmentRepository = appointmentRepository;
        _tenantService = tenantService;
        _context = context;
        _educationPackageService = educationPackageService;
    }

    /// <summary>
    /// Gets tenant settings with caching
    /// </summary>
    private async Task<(int MaxCompensationHours, string ExpirationType)> GetTenantSettingsAsync()
    {
        var tenant = await _tenantService.GetCurrentTenantAsync();
        if (tenant == null)
        {
            // Return default values if tenant not found
            return (10, "Monthly");
        }
        
        return (tenant.MaxCompensationHours, tenant.CompensationExpirationType);
    }

    /// <summary>
    /// Validates if customer can receive more compensation credits.
    /// Checks: Total unused credits duration vs maximum allowed hours
    /// Requirement 3.1: WHEN sistem telafi kredisi oluşturur THEN müşterinin mevcut toplam telafi kredisi saatini hesaplamalıdır
    /// Requirement 3.2: WHEN toplam telafi kredisi hesaplanır THEN sistem maksimum telafi saati parametresini kontrol etmelidir
    /// Requirement 3.3: IF müşterinin toplam telafi kredisi maksimum limiti aşıyorsa THEN sistem yeni kredi oluşturmamalı ve uyarı mesajı göstermelidir
    /// </summary>
    public async Task<bool> CanCreateCompensationCreditAsync(int customerId, int durationMinutes)
    {
        // Get all active (unused and not expired) credits for the customer
        var activeCredits = await _compensationRepository.GetActiveCreditsAsync(customerId);
        
        // Calculate total active minutes
        var totalActiveMinutes = activeCredits.Sum(c => 
        {
            // Get the appointment to find duration
            var appointment = _appointmentRepository.GetByIdAsync(c.MissedAppointmentId).Result;
            return appointment?.DurationMinutes ?? 0;
        });
        
        // Get max minutes from tenant settings
        var settings = await GetTenantSettingsAsync();
        var maxMinutes = settings.MaxCompensationHours * 60;
        
        // Check if adding new credit would exceed limit
        return (totalActiveMinutes + durationMinutes) <= maxMinutes;
    }

    /// <summary>
    /// Calculates expiration date based on system parameters.
    /// Rules: Weekly (end of week) or Monthly (end of month)
    /// Constraint: Cannot exceed package end date
    /// Requirement 2.5: WHEN telafi kredisi oluşturulur THEN sistem kredinin geçerlilik süresini sistem parametrelerine göre hesaplamalıdır
    /// Requirement 6.1: WHEN sistem telafi kredisi oluşturur THEN sistem parametrelerinden geçerlilik süresi tipini (haftalık/aylık) okumalıdır
    /// Requirement 6.2: IF geçerlilik süresi tipi "haftalık" ise THEN sistem kredi geçerlilik tarihini iptal edilen randevunun haftasının son günü olarak ayarlamalıdır
    /// Requirement 6.3: IF geçerlilik süresi tipi "aylık" ise THEN sistem kredi geçerlilik tarihini iptal edilen randevunun ayının son günü olarak ayarlamalıdır
    /// Requirement 6.4: WHEN kredi geçerlilik tarihi hesaplanır THEN sistem paket bitiş tarihini de kontrol etmeli ve geçerlilik tarihini paket bitiş tarihini aşmayacak şekilde ayarlamalıdır
    /// </summary>
    public DateTime CalculateExpirationDate(DateTime missedAppointmentDate, DateTime packageEndDate, string expirationType)
    {
        DateTime calculatedExpiration;

        if (expirationType.Equals("Weekly", StringComparison.OrdinalIgnoreCase))
        {
            // Calculate end of week (Sunday)
            // DayOfWeek.Sunday = 0, so we need to find how many days until Sunday
            int daysUntilSunday = ((int)DayOfWeek.Sunday - (int)missedAppointmentDate.DayOfWeek + 7) % 7;
            if (daysUntilSunday == 0) daysUntilSunday = 7; // If already Sunday, go to next Sunday
            
            calculatedExpiration = missedAppointmentDate.Date.AddDays(daysUntilSunday).AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);
        }
        else // Monthly (default)
        {
            // Calculate end of month
            var lastDayOfMonth = new DateTime(missedAppointmentDate.Year, missedAppointmentDate.Month, 
                DateTime.DaysInMonth(missedAppointmentDate.Year, missedAppointmentDate.Month));
            calculatedExpiration = lastDayOfMonth.AddHours(23).AddMinutes(59).AddSeconds(59);
        }

        // Ensure expiration doesn't exceed package end date
        if (calculatedExpiration > packageEndDate)
        {
            calculatedExpiration = packageEndDate;
        }

        return calculatedExpiration;
    }

    /// <summary>
    /// Creates a telafi credit for a missed appointment.
    /// Requirement 15.1: WHEN a müşteri misses a scheduled randevu THEN the System SHALL automatically create a telafi kredisi
    /// Requirement 15.2: WHEN a telafi kredisi is created THEN the System SHALL enforce that total telafi credits do not exceed the maksimum telafi ders saati
    /// Requirement 15.3: WHEN a telafi kredisi is created THEN the System SHALL set an expiration date based on stüdyo rules
    /// Requirement 15.4: WHEN a telafi kredisi expires THEN the System SHALL mark it as invalid and prevent its use
    /// </summary>
    public async Task<CompensationCredit> CreateCompensationCreditAsync(int customerId, int missedAppointmentId)
    {
        var tenantId = _tenantService.GetCurrentTenantId();

        // Verify the appointment exists and belongs to the customer
        var appointment = await _appointmentRepository.GetByIdAsync(missedAppointmentId);
        if (appointment == null)
        {
            throw new InvalidOperationException("Randevu bulunamadı");
        }

        if (appointment.CustomerId != customerId)
        {
            throw new InvalidOperationException("Randevu bu müşteriye ait değil");
        }

        // Check if a compensation credit already exists for this appointment
        var existingCredit = await _compensationRepository.GetAllAsync();
        if (existingCredit.Any(cc => cc.MissedAppointmentId == missedAppointmentId))
        {
            throw new InvalidOperationException("Bu randevu için zaten telafi kredisi oluşturulmuş");
        }

        // Get tenant settings
        var settings = await GetTenantSettingsAsync();
        
        // Requirement 3.1, 3.2, 3.3: Validate maximum compensation hours limit
        var canCreate = await CanCreateCompensationCreditAsync(customerId, appointment.DurationMinutes);
        if (!canCreate)
        {
            throw new InvalidOperationException($"Maksimum telafi saati limitine ({settings.MaxCompensationHours} saat) ulaşıldı. Yeni telafi kredisi oluşturulamaz");
        }

        // Get customer's active package to determine package end date
        var customerPackage = await _educationPackageService.GetActiveCustomerPackageAsync(customerId);
        if (customerPackage == null)
        {
            throw new InvalidOperationException("Müşterinin aktif paketi bulunamadı");
        }

        // Requirement 2.5, 6.1, 6.2, 6.3, 6.4: Calculate expiration date based on system parameters
        var expirationDate = CalculateExpirationDate(
            appointment.DateTime, 
            customerPackage.EndDate, 
            settings.ExpirationType);

        var compensationCredit = new CompensationCredit
        {
            TenantId = tenantId,
            CustomerId = customerId,
            MissedAppointmentId = missedAppointmentId,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expirationDate,
            IsUsed = false,
            UsedInAppointmentId = null,
            UsedAt = null
        };

        var created = await _compensationRepository.AddAsync(compensationCredit);
        await _context.SaveChangesAsync();

        return created;
    }

    /// <summary>
    /// Checks if a customer has available compensation credits.
    /// Requirement 15.4: Expired credits are automatically excluded
    /// </summary>
    public async Task<bool> HasAvailableCompensationCreditAsync(int customerId)
    {
        var activeCreditCount = await _compensationRepository.GetActiveCreditCountAsync(customerId);
        return activeCreditCount > 0;
    }

    /// <summary>
    /// Gets all active (unused and not expired) compensation credits for a customer.
    /// Requirement 15.4: Only returns non-expired credits
    /// Requirement 4.1: WHEN yönetici müşteri detay sayfasını açar THEN sistem müşterinin aktif telafi kredilerini listelemelidir
    /// Requirement 4.2: WHEN telafi kredileri listelenir THEN sistem her kredi için (oluşturulma tarihi, geçerlilik süresi, kaynak randevu bilgisi, kullanım durumu) bilgilerini göstermelidir
    /// </summary>
    public async Task<IEnumerable<CompensationCreditDto>> GetActiveCreditsAsync(int customerId)
    {
        var credits = await _compensationRepository.GetActiveCreditsAsync(customerId);
        
        var creditDtos = new List<CompensationCreditDto>();
        
        foreach (var credit in credits)
        {
            var missedAppointment = await _appointmentRepository.GetByIdAsync(credit.MissedAppointmentId);
            if (missedAppointment == null) continue;
            
            // Get trainer and room information
            var trainer = await _context.Trainers.FindAsync(missedAppointment.TrainerId);
            var room = await _context.Rooms.FindAsync(missedAppointment.RoomId);
            var customer = await _context.Customers.FindAsync(credit.CustomerId);
            
            creditDtos.Add(new CompensationCreditDto
            {
                Id = credit.Id,
                CustomerId = credit.CustomerId,
                CustomerName = customer != null ? $"{customer.FirstName} {customer.LastName}" : "Bilinmeyen",
                MissedAppointmentId = credit.MissedAppointmentId,
                MissedAppointmentDate = missedAppointment.DateTime,
                MissedAppointmentTrainer = trainer != null ? $"{trainer.FirstName} {trainer.LastName}" : "Bilinmeyen",
                MissedAppointmentRoom = room?.Name ?? "Bilinmeyen",
                DurationMinutes = missedAppointment.DurationMinutes,
                CreatedAt = credit.CreatedAt,
                ExpiresAt = credit.ExpiresAt,
                IsUsed = credit.IsUsed,
                UsedInAppointmentId = credit.UsedInAppointmentId,
                UsedAt = credit.UsedAt
            });
        }
        
        return creditDtos;
    }

    /// <summary>
    /// Uses a compensation credit for a telafi appointment.
    /// </summary>
    public async Task UseCompensationCreditAsync(int creditId, int appointmentId)
    {
        var credit = await _compensationRepository.GetByIdAsync(creditId);
        if (credit == null)
        {
            throw new InvalidOperationException("Telafi kredisi bulunamadı");
        }

        if (credit.IsUsed)
        {
            throw new InvalidOperationException("Bu telafi kredisi zaten kullanılmış");
        }

        // Requirement 15.4: Check if credit has expired
        if (credit.ExpiresAt <= DateTime.UtcNow)
        {
            throw new InvalidOperationException("Bu telafi kredisinin süresi dolmuş");
        }

        credit.IsUsed = true;
        credit.UsedInAppointmentId = appointmentId;
        credit.UsedAt = DateTime.UtcNow;

        await _compensationRepository.UpdateAsync(credit);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Gets the oldest available compensation credit for a customer.
    /// Uses FIFO (First In, First Out) approach.
    /// </summary>
    public async Task<CompensationCredit?> GetOldestAvailableCreditAsync(int customerId)
    {
        return await _compensationRepository.GetOldestAvailableCreditAsync(customerId);
    }

    /// <summary>
    /// Gets cancelled appointments report with compensation credit status.
    /// Requirement 7.1: WHEN yönetici randevu raporunu görüntüler THEN sistem iptal edilen randevuları ayrı bir bölümde listelemelidir
    /// Requirement 7.2: WHEN iptal raporu görüntülenir THEN sistem her iptal için (iptal tarihi, iptal eden kullanıcı, müşteri, eğitmen, telafi kredisi durumu) bilgilerini göstermelidir
    /// </summary>
    public async Task<IEnumerable<CancelledAppointmentReportDto>> GetCancelledAppointmentsReportAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        
        // Get all cancelled appointments
        var query = _context.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Trainer)
            .Include(a => a.Room)
            .Where(a => a.TenantId == tenantId && a.Status == Domain.Enums.AppointmentStatus.Cancelled);
        
        // Apply date filters if provided
        if (startDate.HasValue)
        {
            query = query.Where(a => a.DateTime >= startDate.Value);
        }
        
        if (endDate.HasValue)
        {
            query = query.Where(a => a.DateTime <= endDate.Value);
        }
        
        var cancelledAppointments = await query
            .OrderByDescending(a => a.DateTime)
            .ToListAsync();
        
        var reportDtos = new List<CancelledAppointmentReportDto>();
        
        foreach (var appointment in cancelledAppointments)
        {
            // Find compensation credit for this appointment
            var compensationCredit = await _compensationRepository.GetAllAsync();
            var credit = compensationCredit.FirstOrDefault(cc => cc.MissedAppointmentId == appointment.Id);
            
            var dto = new CancelledAppointmentReportDto
            {
                AppointmentId = appointment.Id,
                AppointmentDate = appointment.DateTime,
                DurationMinutes = appointment.DurationMinutes,
                CustomerName = appointment.Customer != null 
                    ? $"{appointment.Customer.FirstName} {appointment.Customer.LastName}" 
                    : "Bilinmeyen",
                TrainerName = appointment.Trainer != null 
                    ? $"{appointment.Trainer.FirstName} {appointment.Trainer.LastName}" 
                    : "Bilinmeyen",
                RoomName = appointment.Room?.Name ?? "Bilinmeyen",
                CancelledAt = appointment.CreatedAt, // Using CreatedAt as proxy for cancellation time
                CancelledByUser = "Admin", // TODO: Track actual user who cancelled
                Status = appointment.Status,
                HasCompensationCredit = credit != null,
                CompensationCreditId = credit?.Id,
                CompensationCreditUsed = credit?.IsUsed,
                CompensationCreditExpired = credit != null && !credit.IsUsed && credit.ExpiresAt <= DateTime.UtcNow,
                CompensationCreditExpiresAt = credit?.ExpiresAt
            };
            
            reportDtos.Add(dto);
        }
        
        return reportDtos;
    }

    /// <summary>
    /// Gets compensation credits grouped by status (active, used, expired).
    /// Requirement 7.3: WHEN yönetici telafi kredisi raporunu görüntüler THEN sistem tüm telafi kredilerini (aktif, kullanılmış, süresi dolmuş) durumlarına göre gruplandırmalıdır
    /// </summary>
    public async Task<CompensationCreditsGroupedDto> GetCompensationCreditsGroupedAsync(int? customerId = null)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        
        // Get all compensation credits for the tenant
        var query = _context.CompensationCredits
            .Include(cc => cc.Customer)
            .Where(cc => cc.TenantId == tenantId);
        
        // Filter by customer if provided
        if (customerId.HasValue)
        {
            query = query.Where(cc => cc.CustomerId == customerId.Value);
        }
        
        var allCredits = await query.ToListAsync();
        
        var now = DateTime.UtcNow;
        var grouped = new CompensationCreditsGroupedDto();
        
        foreach (var credit in allCredits)
        {
            var missedAppointment = await _appointmentRepository.GetByIdAsync(credit.MissedAppointmentId);
            if (missedAppointment == null) continue;
            
            var trainer = await _context.Trainers.FindAsync(missedAppointment.TrainerId);
            var room = await _context.Rooms.FindAsync(missedAppointment.RoomId);
            var customer = await _context.Customers.FindAsync(credit.CustomerId);
            
            var creditDto = new CompensationCreditDto
            {
                Id = credit.Id,
                CustomerId = credit.CustomerId,
                CustomerName = customer != null ? $"{customer.FirstName} {customer.LastName}" : "Bilinmeyen",
                MissedAppointmentId = credit.MissedAppointmentId,
                MissedAppointmentDate = missedAppointment.DateTime,
                MissedAppointmentTrainer = trainer != null ? $"{trainer.FirstName} {trainer.LastName}" : "Bilinmeyen",
                MissedAppointmentRoom = room?.Name ?? "Bilinmeyen",
                DurationMinutes = missedAppointment.DurationMinutes,
                CreatedAt = credit.CreatedAt,
                ExpiresAt = credit.ExpiresAt,
                IsUsed = credit.IsUsed,
                UsedInAppointmentId = credit.UsedInAppointmentId,
                UsedAt = credit.UsedAt
            };
            
            // Group by status
            if (credit.IsUsed)
            {
                grouped.UsedCredits.Add(creditDto);
            }
            else if (credit.ExpiresAt <= now)
            {
                grouped.ExpiredCredits.Add(creditDto);
            }
            else
            {
                grouped.ActiveCredits.Add(creditDto);
            }
        }
        
        return grouped;
    }

    /// <summary>
    /// Calculates compensation credit statistics.
    /// Requirement 7.4: WHEN telafi raporu görüntülenir THEN sistem toplam telafi kredisi istatistiklerini (oluşturulan, kullanılan, süresi dolan) göstermelidir
    /// </summary>
    public async Task<CompensationStatisticsDto> GetCompensationStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        
        // Get all compensation credits for the tenant
        var query = _context.CompensationCredits
            .Where(cc => cc.TenantId == tenantId);
        
        // Apply date filters if provided (based on creation date)
        if (startDate.HasValue)
        {
            query = query.Where(cc => cc.CreatedAt >= startDate.Value);
        }
        
        if (endDate.HasValue)
        {
            query = query.Where(cc => cc.CreatedAt <= endDate.Value);
        }
        
        var allCredits = await query.ToListAsync();
        var now = DateTime.UtcNow;
        
        var statistics = new CompensationStatisticsDto
        {
            TotalCreated = allCredits.Count
        };
        
        // Calculate statistics
        var usedCredits = allCredits.Where(cc => cc.IsUsed).ToList();
        var expiredCredits = allCredits.Where(cc => !cc.IsUsed && cc.ExpiresAt <= now).ToList();
        var activeCredits = allCredits.Where(cc => !cc.IsUsed && cc.ExpiresAt > now).ToList();
        
        statistics.TotalUsed = usedCredits.Count;
        statistics.TotalExpired = expiredCredits.Count;
        statistics.TotalActive = activeCredits.Count;
        
        // Calculate hours for each category
        foreach (var credit in allCredits)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(credit.MissedAppointmentId);
            if (appointment == null) continue;
            
            var hours = appointment.DurationMinutes / 60;
            
            if (credit.IsUsed)
            {
                statistics.TotalUsedHours += hours;
            }
            else if (credit.ExpiresAt <= now)
            {
                statistics.TotalExpiredHours += hours;
            }
            else
            {
                statistics.TotalActiveHours += hours;
            }
        }
        
        statistics.TotalCreatedHours = statistics.TotalUsedHours + statistics.TotalExpiredHours + statistics.TotalActiveHours;
        
        // Calculate rates
        if (statistics.TotalCreated > 0)
        {
            statistics.UsageRate = (decimal)statistics.TotalUsed / statistics.TotalCreated * 100;
            statistics.ExpirationRate = (decimal)statistics.TotalExpired / statistics.TotalCreated * 100;
        }
        
        return statistics;
    }
}
