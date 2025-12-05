using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

/// <summary>
/// Service for automatic scheduling of lesson days based on package configuration
/// Implements the distribution table logic for 2-day and 3-day packages
/// </summary>
public class AutomaticSchedulingService : IAutomaticSchedulingService
{
    // Distribution table for 2-day packages
    // Key: Starting day, Value: List of lesson days (including the starting day)
    private static readonly Dictionary<DayOfWeek, List<DayOfWeek>> TwoDayDistribution = new()
    {
        { DayOfWeek.Monday, new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Thursday } },
        { DayOfWeek.Tuesday, new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Friday } },
        { DayOfWeek.Wednesday, new List<DayOfWeek> { DayOfWeek.Wednesday, DayOfWeek.Saturday } },
        { DayOfWeek.Thursday, new List<DayOfWeek> { DayOfWeek.Thursday, DayOfWeek.Monday } },
        { DayOfWeek.Friday, new List<DayOfWeek> { DayOfWeek.Friday, DayOfWeek.Tuesday } },
        { DayOfWeek.Saturday, new List<DayOfWeek> { DayOfWeek.Saturday, DayOfWeek.Wednesday } },
        { DayOfWeek.Sunday, new List<DayOfWeek> { DayOfWeek.Sunday, DayOfWeek.Thursday } }
    };

    // Distribution table for 3-day packages
    // Key: Starting day, Value: List of lesson days (including the starting day)
    private static readonly Dictionary<DayOfWeek, List<DayOfWeek>> ThreeDayDistribution = new()
    {
        { DayOfWeek.Monday, new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday } },
        { DayOfWeek.Tuesday, new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Thursday, DayOfWeek.Saturday } },
        { DayOfWeek.Wednesday, new List<DayOfWeek> { DayOfWeek.Wednesday, DayOfWeek.Friday, DayOfWeek.Monday } },
        { DayOfWeek.Thursday, new List<DayOfWeek> { DayOfWeek.Thursday, DayOfWeek.Saturday, DayOfWeek.Tuesday } },
        { DayOfWeek.Friday, new List<DayOfWeek> { DayOfWeek.Friday, DayOfWeek.Monday, DayOfWeek.Wednesday } },
        { DayOfWeek.Saturday, new List<DayOfWeek> { DayOfWeek.Saturday, DayOfWeek.Tuesday, DayOfWeek.Thursday } },
        { DayOfWeek.Sunday, new List<DayOfWeek> { DayOfWeek.Sunday, DayOfWeek.Wednesday, DayOfWeek.Friday } }
    };

    /// <summary>
    /// Suggests lesson days for a customer based on their first lesson day and package configuration
    /// </summary>
    /// <param name="firstLessonDay">The day of week for the first lesson</param>
    /// <param name="weeklyLessonCount">Number of lessons per week from the package</param>
    /// <returns>List of suggested days of the week for lessons</returns>
    /// <exception cref="ArgumentException">Thrown when weeklyLessonCount is not supported</exception>
    public List<DayOfWeek> SuggestLessonDays(DayOfWeek firstLessonDay, int weeklyLessonCount)
    {
        return GetDistributionPattern(firstLessonDay, weeklyLessonCount);
    }

    /// <summary>
    /// Gets the distribution pattern for a given starting day and lesson count
    /// </summary>
    /// <param name="startingDay">The starting day of the week</param>
    /// <param name="weeklyLessonCount">Number of lessons per week</param>
    /// <returns>List of days of the week for lessons</returns>
    /// <exception cref="ArgumentException">Thrown when weeklyLessonCount is not supported (only 2 and 3 are supported)</exception>
    public List<DayOfWeek> GetDistributionPattern(DayOfWeek startingDay, int weeklyLessonCount)
    {
        return weeklyLessonCount switch
        {
            2 => GetTwoDayPattern(startingDay),
            3 => GetThreeDayPattern(startingDay),
            _ => throw new ArgumentException(
                $"Haftalık ders sayısı {weeklyLessonCount} desteklenmiyor. Sadece 2 veya 3 günlük paketler için otomatik dağılım yapılabilir.",
                nameof(weeklyLessonCount))
        };
    }

    /// <summary>
    /// Gets the 2-day distribution pattern for a given starting day
    /// </summary>
    private List<DayOfWeek> GetTwoDayPattern(DayOfWeek startingDay)
    {
        if (TwoDayDistribution.TryGetValue(startingDay, out var pattern))
        {
            return new List<DayOfWeek>(pattern);
        }

        throw new ArgumentException($"Başlangıç günü {startingDay} için 2 günlük dağılım bulunamadı.", nameof(startingDay));
    }

    /// <summary>
    /// Gets the 3-day distribution pattern for a given starting day
    /// </summary>
    private List<DayOfWeek> GetThreeDayPattern(DayOfWeek startingDay)
    {
        if (ThreeDayDistribution.TryGetValue(startingDay, out var pattern))
        {
            return new List<DayOfWeek>(pattern);
        }

        throw new ArgumentException($"Başlangıç günü {startingDay} için 3 günlük dağılım bulunamadı.", nameof(startingDay));
    }
}
