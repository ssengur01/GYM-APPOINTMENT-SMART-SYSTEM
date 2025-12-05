using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Application.DTOs;

public class EmailReminderDto
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public DateTime AppointmentDateTime { get; set; }
    public DateTime ScheduledSendTime { get; set; }
    public EmailReminderStatus Status { get; set; }
    public int RetryCount { get; set; }
    public DateTime? SentAt { get; set; }
    public string? ErrorMessage { get; set; }
}
