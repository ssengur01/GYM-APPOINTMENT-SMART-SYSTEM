using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// DTO for cancelled appointment report
/// Requirement 7.1: WHEN yönetici randevu raporunu görüntüler THEN sistem iptal edilen randevuları ayrı bir bölümde listelemelidir
/// Requirement 7.2: WHEN iptal raporu görüntülenir THEN sistem her iptal için (iptal tarihi, iptal eden kullanıcı, müşteri, eğitmen, telafi kredisi durumu) bilgilerini göstermelidir
/// </summary>
public class CancelledAppointmentReportDto
{
    public int AppointmentId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public int DurationMinutes { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string TrainerName { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public DateTime CancelledAt { get; set; }
    public string CancelledByUser { get; set; } = string.Empty;
    public AppointmentStatus Status { get; set; }
    
    // Compensation credit information
    public bool HasCompensationCredit { get; set; }
    public int? CompensationCreditId { get; set; }
    public bool? CompensationCreditUsed { get; set; }
    public bool? CompensationCreditExpired { get; set; }
    public DateTime? CompensationCreditExpiresAt { get; set; }
}
