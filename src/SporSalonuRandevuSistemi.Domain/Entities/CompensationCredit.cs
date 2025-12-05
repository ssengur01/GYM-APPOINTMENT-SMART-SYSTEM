using SporSalonuRandevuSistemi.Domain.Common;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class CompensationCredit : BaseEntity
{
    public int CustomerId { get; set; }
    public int MissedAppointmentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
    public int? UsedInAppointmentId { get; set; }
    public DateTime? UsedAt { get; set; }
    
    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public Appointment MissedAppointment { get; set; } = null!;
    public Appointment? UsedInAppointment { get; set; }
}
