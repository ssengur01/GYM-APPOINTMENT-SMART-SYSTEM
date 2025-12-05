using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class EmailReminderService : IEmailReminderService
{
    private readonly IEmailReminderRepository _emailReminderRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ITenantService _tenantService;
    private readonly ApplicationDbContext _context;

    public EmailReminderService(
        IEmailReminderRepository emailReminderRepository,
        IAppointmentRepository appointmentRepository,
        ITenantService tenantService,
        ApplicationDbContext context)
    {
        _emailReminderRepository = emailReminderRepository;
        _appointmentRepository = appointmentRepository;
        _tenantService = tenantService;
        _context = context;
    }

    /// <summary>
    /// Creates a reminder for an appointment.
    /// Requirement 1.1: Creates email reminder when appointment is created
    /// </summary>
    public async Task CreateReminderForAppointmentAsync(int appointmentId)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        // Get appointment with customer details
        var appointment = await _context.Appointments
            .Include(a => a.Customer)
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.TenantId == tenantId);

        if (appointment == null)
        {
            throw new InvalidOperationException("Randevu bulunamadı");
        }

        // Skip if customer has no email
        if (string.IsNullOrWhiteSpace(appointment.Customer.Email))
        {
            // Log warning but don't throw - this is not a critical error
            Console.WriteLine($"[EMAIL REMINDER] Customer {appointment.CustomerId} has no email address. Skipping reminder creation.");
            return;
        }

        // Check if reminder already exists
        var existingReminder = await _emailReminderRepository.GetByAppointmentIdAsync(appointmentId);
        if (existingReminder != null)
        {
            // Reminder already exists, skip creation
            return;
        }

        // Calculate scheduled send time: 24 hours before appointment
        var scheduledSendTime = appointment.DateTime.AddHours(-24);

        // Create email reminder
        var emailReminder = new EmailReminder
        {
            TenantId = tenantId,
            AppointmentId = appointmentId,
            CustomerId = appointment.CustomerId,
            ScheduledSendTime = scheduledSendTime,
            Status = EmailReminderStatus.Pending,
            RetryCount = 0,
            CreatedAt = DateTime.UtcNow
        };

        await _emailReminderRepository.AddAsync(emailReminder);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Cancels a reminder for an appointment.
    /// Requirement 1.5: Cancels reminder when appointment is cancelled
    /// </summary>
    public async Task CancelReminderForAppointmentAsync(int appointmentId)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        // Get the reminder for this appointment
        var reminder = await _context.EmailReminders
            .FirstOrDefaultAsync(er => er.AppointmentId == appointmentId && 
                                      er.TenantId == tenantId &&
                                      er.Status == EmailReminderStatus.Pending);

        if (reminder == null)
        {
            // No pending reminder found, nothing to cancel
            return;
        }

        // Update status to Cancelled
        reminder.Status = EmailReminderStatus.Cancelled;
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Gets reminder history for the current tenant.
    /// Requirement 5.2: Displays list of sent emails
    /// </summary>
    public async Task<IEnumerable<EmailReminderDto>> GetReminderHistoryAsync(DateTime startDate, DateTime endDate)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        var reminders = await _emailReminderRepository.GetReminderHistoryAsync(tenantId, startDate, endDate);

        // Load related data for DTOs
        var reminderIds = reminders.Select(r => r.Id).ToList();
        var remindersWithDetails = await _context.EmailReminders
            .Include(er => er.Customer)
            .Include(er => er.Appointment)
            .Where(er => reminderIds.Contains(er.Id))
            .ToListAsync();

        // Map to DTOs
        var dtos = new List<EmailReminderDto>();
        foreach (var er in remindersWithDetails)
        {
            dtos.Add(new EmailReminderDto
            {
                Id = er.Id,
                AppointmentId = er.AppointmentId,
                CustomerId = er.CustomerId,
                CustomerName = $"{er.Customer.FirstName} {er.Customer.LastName}",
                CustomerEmail = er.Customer.Email,
                AppointmentDateTime = er.Appointment.DateTime,
                ScheduledSendTime = er.ScheduledSendTime,
                Status = er.Status,
                RetryCount = er.RetryCount,
                SentAt = er.SentAt,
                ErrorMessage = er.ErrorMessage
            });
        }
        
        return dtos;
    }

    /// <summary>
    /// Gets a specific reminder by ID.
    /// Requirement 5.2: Get specific reminder details
    /// </summary>
    public async Task<EmailReminderDto?> GetReminderByIdAsync(int id)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        var reminder = await _context.EmailReminders
            .Include(er => er.Customer)
            .Include(er => er.Appointment)
            .FirstOrDefaultAsync(er => er.Id == id && er.TenantId == tenantId);

        if (reminder == null)
        {
            return null;
        }

        return new EmailReminderDto
        {
            Id = reminder.Id,
            AppointmentId = reminder.AppointmentId,
            CustomerId = reminder.CustomerId,
            CustomerName = $"{reminder.Customer.FirstName} {reminder.Customer.LastName}",
            CustomerEmail = reminder.Customer.Email,
            AppointmentDateTime = reminder.Appointment.DateTime,
            ScheduledSendTime = reminder.ScheduledSendTime,
            Status = reminder.Status,
            RetryCount = reminder.RetryCount,
            SentAt = reminder.SentAt,
            ErrorMessage = reminder.ErrorMessage
        };
    }
}
