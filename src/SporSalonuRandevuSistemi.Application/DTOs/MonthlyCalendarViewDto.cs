namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Represents a monthly calendar view with daily occupancy summaries.
/// Requirement 13.3: Display a monthly calendar with daily occupancy summaries
/// </summary>
public class MonthlyCalendarViewDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public List<DailySummaryDto> DailySummaries { get; set; } = new();
}

public class DailySummaryDto
{
    public DateTime Date { get; set; }
    public int TotalAppointments { get; set; }
    public int TotalOccupancy { get; set; }
    public int TotalCapacity { get; set; }
    public AvailabilityStatus OverallStatus { get; set; }
}
