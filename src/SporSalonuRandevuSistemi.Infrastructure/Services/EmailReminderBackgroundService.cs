using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

/// <summary>
/// Background service for processing and sending email reminders.
/// Requirements 4.1, 4.2: Automatically starts on system startup and checks every 5 minutes
/// </summary>
public class EmailReminderBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<EmailReminderBackgroundService> _logger;
    private readonly IConfiguration _configuration;
    private readonly TimeSpan _checkInterval;
    private readonly int _maxRetryCount;
    private readonly int _batchSize;

    public EmailReminderBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<EmailReminderBackgroundService> logger,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;

        // Load configuration settings with defaults
        _checkInterval = TimeSpan.FromMinutes(
            _configuration.GetValue<int>("EmailReminder:CheckIntervalMinutes", 5));
        _maxRetryCount = _configuration.GetValue<int>("EmailReminder:MaxRetryCount", 3);
        _batchSize = _configuration.GetValue<int>("EmailReminder:BatchSize", 50);

        _logger.LogInformation(
            "EmailReminderBackgroundService initialized with CheckInterval={CheckInterval}, MaxRetryCount={MaxRetryCount}, BatchSize={BatchSize}",
            _checkInterval, _maxRetryCount, _batchSize);
    }

    /// <summary>
    /// Main execution loop for the background service.
    /// Requirement 4.1: Service starts automatically on system startup
    /// Requirement 4.2: Checks every 5 minutes for pending reminders
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("EmailReminderBackgroundService is starting");

        // Wait a bit before starting to ensure application is fully initialized
        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingRemindersAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing email reminders");
            }

            // Wait for the configured interval before next check
            try
            {
                await Task.Delay(_checkInterval, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                // Service is stopping, exit gracefully
                break;
            }
        }

        _logger.LogInformation("EmailReminderBackgroundService is stopping");
    }

    /// <summary>
    /// Processes pending email reminders.
    /// Requirement 1.2: Sends emails when scheduled time is reached
    /// Requirement 4.2: Processes reminders in batches
    /// </summary>
    private async Task ProcessPendingRemindersAsync(CancellationToken stoppingToken)
    {
        // Create a new scope for scoped services
        using var scope = _serviceProvider.CreateScope();
        var emailReminderRepository = scope.ServiceProvider.GetRequiredService<IEmailReminderRepository>();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

        var currentTime = DateTime.UtcNow;
        
        _logger.LogDebug("Checking for pending reminders at {CurrentTime}", currentTime);

        // Query pending reminders where ScheduledSendTime <= current time
        var pendingReminders = await emailReminderRepository.GetPendingRemindersAsync(currentTime);
        var remindersList = pendingReminders.ToList();

        if (!remindersList.Any())
        {
            _logger.LogDebug("No pending reminders found");
            return;
        }

        _logger.LogInformation("Found {Count} pending reminders to process", remindersList.Count);

        // Process reminders in batches
        var batches = remindersList
            .Take(_batchSize)
            .ToList();

        foreach (var reminder in batches)
        {
            if (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            await ProcessSingleReminderAsync(reminder, emailService, emailReminderRepository);
        }
    }

    /// <summary>
    /// Processes a single email reminder.
    /// Requirement 1.2: Sends email for the reminder
    /// Requirement 1.3: Updates status after sending
    /// Requirement 4.3: Implements retry logic
    /// Requirement 4.4: Logs errors
    /// </summary>
    private async Task ProcessSingleReminderAsync(
        Domain.Entities.EmailReminder reminder,
        IEmailService emailService,
        IEmailReminderRepository emailReminderRepository)
    {
        try
        {
            _logger.LogInformation(
                "Processing reminder {ReminderId} for appointment {AppointmentId}",
                reminder.Id, reminder.AppointmentId);

            // Attempt to send email
            var success = await emailService.SendReminderEmailAsync(reminder);

            if (success)
            {
                // Requirement 1.3: Update status to Sent on success
                // Requirement 1.3: Set SentAt timestamp
                reminder.Status = EmailReminderStatus.Sent;
                reminder.SentAt = DateTime.UtcNow;
                reminder.ErrorMessage = null;

                await emailReminderRepository.UpdateAsync(reminder);

                _logger.LogInformation(
                    "Successfully sent reminder {ReminderId} for appointment {AppointmentId}",
                    reminder.Id, reminder.AppointmentId);
            }
            else
            {
                // Email sending failed
                await HandleEmailFailureAsync(reminder, emailReminderRepository, "Email sending returned false");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Exception occurred while processing reminder {ReminderId}",
                reminder.Id);

            await HandleEmailFailureAsync(reminder, emailReminderRepository, ex.Message);
        }
    }

    /// <summary>
    /// Handles email sending failures with retry logic.
    /// Requirement 4.3: Retry up to 3 times
    /// Requirement 4.4: Log error message and set status to Failed after max retries
    /// </summary>
    private async Task HandleEmailFailureAsync(
        Domain.Entities.EmailReminder reminder,
        IEmailReminderRepository emailReminderRepository,
        string errorMessage)
    {
        // Requirement 4.3: Increment RetryCount on failure
        reminder.RetryCount++;
        reminder.ErrorMessage = errorMessage;

        // Requirement 4.3: Set Status to Failed after max retries
        if (reminder.RetryCount >= _maxRetryCount)
        {
            reminder.Status = EmailReminderStatus.Failed;
            
            _logger.LogError(
                "Reminder {ReminderId} failed after {RetryCount} attempts. Error: {ErrorMessage}",
                reminder.Id, reminder.RetryCount, errorMessage);
        }
        else
        {
            _logger.LogWarning(
                "Reminder {ReminderId} failed (attempt {RetryCount}/{MaxRetryCount}). Will retry. Error: {ErrorMessage}",
                reminder.Id, reminder.RetryCount, _maxRetryCount, errorMessage);
        }

        await emailReminderRepository.UpdateAsync(reminder);
    }
}
