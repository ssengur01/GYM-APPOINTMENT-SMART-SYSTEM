using SporSalonuRandevuSistemi.Domain.Common;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class Bonus : BaseEntity
{
    public int TrainerId { get; set; }
    public int AppointmentId { get; set; }
    public int BonusRuleId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CalculatedAt { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? PaidAt { get; set; }
    
    // Navigation properties
    public Trainer Trainer { get; set; } = null!;
    public Appointment Appointment { get; set; } = null!;
    public BonusRule BonusRule { get; set; } = null!;
}
