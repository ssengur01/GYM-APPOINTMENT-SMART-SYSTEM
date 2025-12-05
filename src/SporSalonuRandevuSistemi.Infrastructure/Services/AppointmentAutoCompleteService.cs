using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

/// <summary>
/// Background service that automatically marks past scheduled appointments as completed.
/// Runs every 5 minutes to check for appointments that have passed their end time.
/// </summary>
public class AppointmentAutoCompleteService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AppointmentAutoCompleteService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);

    public AppointmentAutoCompleteService(
        IServiceProvider serviceProvider,
        ILogger<AppointmentAutoCompleteService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Appointment Auto-Complete Service started");

        // Run immediately on startup
        try
        {
            await AutoCompleteAppointmentsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while auto-completing appointments on startup");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(_interval, stoppingToken);
            
            try
            {
                await AutoCompleteAppointmentsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while auto-completing appointments");
            }
        }

        _logger.LogInformation("Appointment Auto-Complete Service stopped");
    }

    private async Task AutoCompleteAppointmentsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var now = DateTime.UtcNow;

        // Find all scheduled appointments that have passed their end time
        var pastAppointments = await context.Appointments
            .Where(a => a.Status == AppointmentStatus.Scheduled &&
                       a.DateTime.AddMinutes(a.DurationMinutes) < now)
            .ToListAsync();

        if (pastAppointments.Any())
        {
            _logger.LogInformation($"Auto-completing {pastAppointments.Count} past appointments");

            foreach (var appointment in pastAppointments)
            {
                appointment.Status = AppointmentStatus.Completed;
                appointment.AttendanceConfirmed = true;
                appointment.AttendanceConfirmedAt = now;
            }

            await context.SaveChangesAsync();

            _logger.LogInformation($"Successfully auto-completed {pastAppointments.Count} appointments");
        }
    }
}
