using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

/// <summary>
/// Service for generating calendar views with occupancy information.
/// Requirements: 13.1, 13.2, 13.3, 13.4
/// </summary>
public interface ICalendarService
{
    /// <summary>
    /// Gets a daily calendar view with all rooms and hourly time slots.
    /// Requirement 13.1: Display all salonlar with hourly time slots and occupancy information
    /// Requirement 13.4: Show dolu sayısı, boş sayısı, and toplam kapasite with color coding
    /// </summary>
    Task<DailyCalendarViewDto> GetDailyViewAsync(DateTime date);
    
    /// <summary>
    /// Gets a weekly calendar view with 7 days.
    /// Requirement 13.2: Display seven days with all salonlar and their occupancy status
    /// </summary>
    Task<WeeklyCalendarViewDto> GetWeeklyViewAsync(DateTime weekStartDate);
    
    /// <summary>
    /// Gets a monthly calendar view with daily summaries.
    /// Requirement 13.3: Display a monthly calendar with daily occupancy summaries
    /// </summary>
    Task<MonthlyCalendarViewDto> GetMonthlyViewAsync(int year, int month);
}
