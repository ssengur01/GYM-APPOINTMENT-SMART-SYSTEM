namespace SporSalonuRandevuSistemi.Application.DTOs;

public class UpdateEducationPackageDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int WeeklyLessonCount { get; set; }
    public decimal HourlyRate { get; set; }
    public int DurationDays { get; set; }
    public bool IsActive { get; set; }
}
