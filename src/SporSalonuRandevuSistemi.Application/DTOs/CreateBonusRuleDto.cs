using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Application.DTOs;

public class CreateBonusRuleDto
{
    public string Name { get; set; } = string.Empty;
    public BonusCalculationType CalculationType { get; set; }
    public decimal Value { get; set; }
    public int? EducationPackageId { get; set; }
}
