namespace SporSalonuRandevuSistemi.Application.DTOs;

public class CustomerPackageDto
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int CustomerId { get; set; }
    public int EducationPackageId { get; set; }
    public string PackageName { get; set; } = string.Empty;
    public int WeeklyLessonCount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
}
