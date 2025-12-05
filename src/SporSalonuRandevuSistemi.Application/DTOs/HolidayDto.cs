namespace SporSalonuRandevuSistemi.Application.DTOs;

public class HolidayDto
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsOfficial { get; set; }
}
