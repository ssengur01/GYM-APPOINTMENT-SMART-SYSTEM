namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Represents a weekly calendar view with 7 days.
/// Requirement 13.2: Display seven days with all salonlar and their occupancy status
/// </summary>
public class WeeklyCalendarViewDto
{
    public DateTime WeekStartDate { get; set; }
    public DateTime WeekEndDate { get; set; }
    public List<DailyCalendarViewDto> Days { get; set; } = new();
}
