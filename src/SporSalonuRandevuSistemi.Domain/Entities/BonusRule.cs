using SporSalonuRandevuSistemi.Domain.Common;
using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class BonusRule : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public BonusCalculationType CalculationType { get; set; }
    public decimal Value { get; set; }
    public int? EducationPackageId { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation properties
    public EducationPackage? EducationPackage { get; set; }
    public ICollection<Bonus> Bonuses { get; set; } = new List<Bonus>();
}
