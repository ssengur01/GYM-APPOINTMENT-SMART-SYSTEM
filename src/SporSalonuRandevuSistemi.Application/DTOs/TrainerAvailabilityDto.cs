namespace SporSalonuRandevuSistemi.Application.DTOs;

public class TrainerAvailabilityDto
{
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public bool HasShiftAssignment { get; set; }
    public int CurrentOccupancyCount { get; set; }
    public DateTime DateTime { get; set; }
    public string? ShiftName { get; set; }
    public string? Reason { get; set; }
}
