namespace SporSalonuRandevuSistemi.Application.DTOs;

public class CompensationCreditDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int MissedAppointmentId { get; set; }
    public DateTime MissedAppointmentDate { get; set; }
    public string MissedAppointmentTrainer { get; set; } = string.Empty;
    public string MissedAppointmentRoom { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
    public int? UsedInAppointmentId { get; set; }
    public DateTime? UsedAt { get; set; }
    public bool IsExpired => !IsUsed && DateTime.Now > ExpiresAt;
    public bool IsActive => !IsUsed && DateTime.Now <= ExpiresAt;
}
