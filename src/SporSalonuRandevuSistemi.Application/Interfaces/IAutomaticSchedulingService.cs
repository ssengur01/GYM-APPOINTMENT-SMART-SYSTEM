namespace SporSalonuRandevuSistemi.Application.Interfaces;

/// <summary>
/// Service for automatic scheduling of lesson days based on package configuration
/// </summary>
public interface IAutomaticSchedulingService
{
    /// <summary>
    /// Suggests lesson days for a customer based on their first lesson day and package configuration
    /// </summary>
    /// <param name="firstLessonDay">The day of week for the first lesson (0=Sunday, 1=Monday, etc.)</param>
    /// <param name="weeklyLessonCount">Number of lessons per week from the package</param>
    /// <returns>List of suggested day offsets (0-6) for the week</returns>
    List<DayOfWeek> SuggestLessonDays(DayOfWeek firstLessonDay, int weeklyLessonCount);
    
    /// <summary>
    /// Gets the distribution pattern for a given starting day and lesson count
    /// </summary>
    /// <param name="startingDay">The starting day of the week</param>
    /// <param name="weeklyLessonCount">Number of lessons per week</param>
    /// <returns>List of days of the week for lessons</returns>
    List<DayOfWeek> GetDistributionPattern(DayOfWeek startingDay, int weeklyLessonCount);
}
