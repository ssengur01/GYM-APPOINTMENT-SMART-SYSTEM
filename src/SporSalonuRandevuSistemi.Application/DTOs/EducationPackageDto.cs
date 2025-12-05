namespace SporSalonuRandevuSistemi.Application.DTOs;

public class EducationPackageDto
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int WeeklyLessonCount { get; set; }
    public decimal HourlyRate { get; set; }
    public int DurationDays { get; set; }
    public bool IsActive { get; set; }
}
