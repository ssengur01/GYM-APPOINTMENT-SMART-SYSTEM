using SporSalonuRandevuSistemi.Domain.Common;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class EducationPackage : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int WeeklyLessonCount { get; set; }
    public decimal HourlyRate { get; set; }
    public int DurationDays { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation properties
    public ICollection<CustomerPackage> CustomerPackages { get; set; } = new List<CustomerPackage>();
    public ICollection<BonusRule> BonusRules { get; set; } = new List<BonusRule>();
}
