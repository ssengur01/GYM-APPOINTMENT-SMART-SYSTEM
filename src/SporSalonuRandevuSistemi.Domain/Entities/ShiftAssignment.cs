using SporSalonuRandevuSistemi.Domain.Common;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class ShiftAssignment : BaseEntity
{
    public int TrainerId { get; set; }
    public int ShiftDefinitionId { get; set; }
    public DateTime Date { get; set; }
    public bool IsHoliday { get; set; }
    public bool IsOvertimeWork { get; set; }
    
    // Navigation properties
    public Trainer Trainer { get; set; } = null!;
    public ShiftDefinition ShiftDefinition { get; set; } = null!;
}
