namespace SporSalonuRandevuSistemi.Application.DTOs;

public class CreateShiftDefinitionDto
{
    public string Name { get; set; } = string.Empty;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}
