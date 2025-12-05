namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Represents a single cell in the calendar view.
/// Requirements: 13.4
/// </summary>
public class CalendarCellDto
{
    public int RoomId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public DateTime DateTime { get; set; }
    public int OccupiedCount { get; set; }
    public int AvailableCount { get; set; }
    public int TotalCapacity { get; set; }
    public AvailabilityStatus Status { get; set; }
    public List<AppointmentDto> Appointments { get; set; } = new();
}
