using SporSalonuRandevuSistemi.Domain.Common;
using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class EmailReminder : BaseEntity
{
    public int AppointmentId { get; set; }
    public int CustomerId { get; set; }
    public DateTime ScheduledSendTime { get; set; }
    public EmailReminderStatus Status { get; set; }
    public int RetryCount { get; set; }
    public DateTime? SentAt { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public Appointment Appointment { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
}
