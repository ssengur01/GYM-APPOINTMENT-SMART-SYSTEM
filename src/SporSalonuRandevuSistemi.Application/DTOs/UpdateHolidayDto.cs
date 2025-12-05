namespace SporSalonuRandevuSistemi.Application.DTOs;

public class UpdateHolidayDto
{
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsOfficial { get; set; }
}
