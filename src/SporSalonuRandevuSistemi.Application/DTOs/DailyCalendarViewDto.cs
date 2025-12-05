namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Represents a daily calendar view with all rooms and hourly time slots.
/// Requirement 13.1: Display all salonlar with hourly time slots and occupancy information
/// </summary>
public class DailyCalendarViewDto
{
    public DateTime Date { get; set; }
    public List<RoomDto> Rooms { get; set; } = new();
    public List<TimeSlotDto> TimeSlots { get; set; } = new();
    public Dictionary<string, CalendarCellDto> Cells { get; set; } = new();
    
    /// <summary>
    /// Gets a cell by room ID and time slot.
    /// Key format: "RoomId_Hour" (e.g., "1_9" for Room 1 at 9:00)
    /// </summary>
    public string GetCellKey(int roomId, int hour)
    {
        return $"{roomId}_{hour}";
    }
}

public class TimeSlotDto
{
    public int Hour { get; set; }
    public string DisplayTime { get; set; } = string.Empty;
}
