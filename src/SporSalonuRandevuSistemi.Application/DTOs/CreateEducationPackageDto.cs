namespace SporSalonuRandevuSistemi.Application.DTOs;

public class CreateEducationPackageDto
{
    public string Name { get; set; } = string.Empty;
    public int WeeklyLessonCount { get; set; }
    public decimal HourlyRate { get; set; }
    public int DurationDays { get; set; }
}
