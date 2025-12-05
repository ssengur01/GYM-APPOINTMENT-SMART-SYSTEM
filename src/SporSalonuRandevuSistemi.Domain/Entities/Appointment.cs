using SporSalonuRandevuSistemi.Domain.Common;
using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class Appointment : BaseEntity
{
    public int CustomerId { get; set; }
    public int TrainerId { get; set; }
    public int RoomId { get; set; }
    public DateTime DateTime { get; set; }
    public int DurationMinutes { get; set; }
    public AppointmentStatus Status { get; set; }
    public bool IsCompensation { get; set; }
    public int? CompensationCreditId { get; set; }
    public bool IsHolidayWork { get; set; }
    public bool IsOfficialHolidayAppointment { get; set; } = false; // Resmi tatilde oluşturulan randevu mu? (fazla mesai için)
    public bool AttendanceConfirmed { get; set; }
    public DateTime? AttendanceConfirmedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public Trainer Trainer { get; set; } = null!;
    public Room Room { get; set; } = null!;
    public CompensationCredit? CompensationCredit { get; set; }
    public Bonus? Bonus { get; set; }
    public ICollection<EmailReminder> EmailReminders { get; set; } = new List<EmailReminder>();
}
