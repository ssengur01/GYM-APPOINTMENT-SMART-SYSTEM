using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Application.DTOs;

public class BonusRuleDto
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public BonusCalculationType CalculationType { get; set; }
    public decimal Value { get; set; }
    public int? EducationPackageId { get; set; }
    public string? EducationPackageName { get; set; }
    public bool IsActive { get; set; }
}
