namespace SporSalonuRandevuSistemi.Application.DTOs;

public class CreateHolidayDto
{
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsOfficial { get; set; }
}
