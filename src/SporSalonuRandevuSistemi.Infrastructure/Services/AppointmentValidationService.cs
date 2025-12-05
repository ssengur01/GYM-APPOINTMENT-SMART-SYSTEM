using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class AppointmentValidationService : IAppointmentValidationService
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IAutomaticSchedulingService _automaticSchedulingService;

    public AppointmentValidationService(
        IShiftRepository shiftRepository,
        IRoomRepository roomRepository,
        ICustomerRepository customerRepository,
        IAppointmentRepository appointmentRepository,
        IAutomaticSchedulingService automaticSchedulingService)
    {
        _shiftRepository = shiftRepository;
        _roomRepository = roomRepository;
        _customerRepository = customerRepository;
        _appointmentRepository = appointmentRepository;
        _automaticSchedulingService = automaticSchedulingService;
    }

    /// <summary>
    /// Validates that the trainer has an assigned shift for the specified date and time.
    /// Requirement 10.1: WHEN a Stüdyo Yöneticisi creates a randevu THEN the System SHALL validate 
    /// that the eğitmen has an assigned vardiya for the selected date and time
    /// </summary>
    public async Task<bool> ValidateTrainerShiftAsync(int trainerId, DateTime dateTime)
    {
        var date = dateTime.Date;
        var shift = await _shiftRepository.GetTrainerShiftForDateAsync(trainerId, date);
        
        if (shift == null)
        {
            return false;
        }

        // Check if the appointment time falls within the shift time range
        var appointmentTime = dateTime.TimeOfDay;
        return appointmentTime >= shift.ShiftDefinition.StartTime && 
               appointmentTime < shift.ShiftDefinition.EndTime;
    }

    /// <summary>
    /// Validates that the room capacity is not exceeded for the specified time slot.
    /// Requirement 10.2: WHEN a randevu is created THEN the System SHALL validate 
    /// that the salon capacity is not exceeded for that time slot
    /// </summary>
    public async Task<bool> ValidateRoomCapacityAsync(int roomId, DateTime dateTime)
    {
        return await _roomRepository.IsCapacityAvailableAsync(roomId, dateTime);
    }

    /// <summary>
    /// Validates that the customer has an active education package assigned.
    /// Requirement 10.3: WHEN a randevu is created THEN the System SHALL validate 
    /// that the müşteri has an active eğitim paketi assigned
    /// </summary>
    public async Task<bool> ValidateCustomerPackageAsync(int customerId)
    {
        var activePackage = await _customerRepository.GetActivePackageAsync(customerId);
        return activePackage != null && activePackage.IsActive;
    }

    /// <summary>
    /// Validates that the customer's weekly lesson limit is not exceeded.
    /// Requirement 10.5: WHEN a randevu is created THEN the System SHALL validate 
    /// that the müşteri's haftalık ders sayısı limit is not exceeded
    /// Requirement 11.1: WHEN a randevu is being created THEN the System SHALL count 
    /// the müşteri's existing randevular for the current week
    /// Requirement 11.2: WHEN the müşteri's weekly randevu count equals the paket's 
    /// haftalık ders sayısı THEN the System SHALL prevent additional randevu creation for that week
    /// </summary>
    public async Task<bool> ValidateWeeklyLimitAsync(int customerId, DateTime appointmentDate, bool isCompensation = false)
    {
        // Telafi appointments don't count against weekly limit (Requirement 16.1)
        if (isCompensation)
        {
            return true;
        }

        // Use query projection to get only WeeklyLessonCount - optimized query
        var weeklyLessonCount = await _customerRepository.GetActivePackageWeeklyLessonCountAsync(customerId);
        if (weeklyLessonCount == null)
        {
            return false;
        }

        // Get the start of the week (Monday) - Requirement 11.3
        var weekStart = GetWeekStart(appointmentDate);
        
        // Count existing appointments for the week
        var weeklyCount = await _appointmentRepository.GetWeeklyAppointmentCountAsync(customerId, weekStart);
        
        // Check if adding this appointment would exceed the limit
        return weeklyCount < weeklyLessonCount.Value;
    }

    /// <summary>
    /// Validates that the appointment date does not exceed the package end date.
    /// Requirement 8.4: WHEN a paket has a bitiş tarihi THEN the System SHALL prevent 
    /// randevu creation beyond that date
    /// </summary>
    public async Task<bool> ValidatePackageEndDateAsync(int customerId, DateTime appointmentDate)
    {
        // Use query projection to get only EndDate - optimized query
        var packageEndDate = await _customerRepository.GetActivePackageEndDateAsync(customerId);
        if (packageEndDate == null)
        {
            return false;
        }

        return appointmentDate.Date <= packageEndDate.Value.Date;
    }

    /// <summary>
    /// Gets the customer's remaining lesson rights for the current week.
    /// Requirement 11.4: WHEN displaying randevu creation form THEN the System SHALL show 
    /// the müşteri's remaining ders hakkı for the current week
    /// </summary>
    public async Task<int> GetRemainingWeeklyLessonsAsync(int customerId, DateTime weekDate)
    {
        // Use query projection to get only WeeklyLessonCount - optimized query
        var weeklyLessonCount = await _customerRepository.GetActivePackageWeeklyLessonCountAsync(customerId);
        if (weeklyLessonCount == null)
        {
            return 0;
        }

        var weekStart = GetWeekStart(weekDate);
        var weeklyCount = await _appointmentRepository.GetWeeklyAppointmentCountAsync(customerId, weekStart);
        
        var remaining = weeklyLessonCount.Value - weeklyCount;
        return Math.Max(0, remaining);
    }

    /// <summary>
    /// Validates that the appointment day matches the customer's weekly lesson day rotation pattern.
    /// Requirement 12.1: WHEN a randevu is being created THEN the System SHALL determine the müşteri's 
    /// assigned ders günleri based on their first randevu day and paket's haftalık ders sayısı
    /// Requirement 12.2: WHEN the randevu day does not match the assigned ders günleri pattern 
    /// THEN the System SHALL prevent randevu creation
    /// </summary>
    public async Task<bool> ValidateLessonDayRotationAsync(int customerId, DateTime appointmentDate, bool isCompensation = false)
    {
        // Telafi appointments are exempt from lesson day rotation rules
        if (isCompensation)
        {
            return true;
        }

        // Get customer's active package to determine weekly lesson count
        var weeklyLessonCount = await _customerRepository.GetActivePackageWeeklyLessonCountAsync(customerId);
        if (weeklyLessonCount == null)
        {
            return false;
        }

        // Only validate for 2-day and 3-day packages
        if (weeklyLessonCount.Value != 2 && weeklyLessonCount.Value != 3)
        {
            // For other package types, allow any day
            return true;
        }

        // Get the start of the current week
        var weekStart = GetWeekStart(appointmentDate);
        var weekEnd = weekStart.AddDays(7);

        // Get customer's existing appointments for this week (excluding compensation)
        var weeklyAppointments = await _appointmentRepository.GetAppointmentsByCustomerAndDateRangeAsync(
            customerId, weekStart, weekEnd, excludeCompensation: true);

        var appointmentDayOfWeek = appointmentDate.DayOfWeek;

        // Debug logging
        Console.WriteLine($"[ROTATION DEBUG] Customer: {customerId}, Appointment Date: {appointmentDate:yyyy-MM-dd}, Day: {appointmentDayOfWeek}");
        Console.WriteLine($"[ROTATION DEBUG] Week Start: {weekStart:yyyy-MM-dd}, Week End: {weekEnd:yyyy-MM-dd}");
        Console.WriteLine($"[ROTATION DEBUG] Weekly Lesson Count: {weeklyLessonCount.Value}");
        Console.WriteLine($"[ROTATION DEBUG] Existing Appointments This Week: {weeklyAppointments.Count()}");

        // If this is the first appointment of the week, it establishes the pattern
        if (!weeklyAppointments.Any())
        {
            Console.WriteLine($"[ROTATION DEBUG] First appointment of the week - ALLOWED");
            return true; // First appointment can be on any day
        }

        // Get the first appointment day to determine the rotation pattern
        var firstAppointment = weeklyAppointments.OrderBy(a => a.DateTime).First();
        var firstDayOfWeek = firstAppointment.DateTime.DayOfWeek;

        Console.WriteLine($"[ROTATION DEBUG] First Appointment: {firstAppointment.DateTime:yyyy-MM-dd HH:mm}, Day: {firstDayOfWeek}");

        // Get the allowed lesson days based on the first appointment day and weekly lesson count
        var allowedDays = _automaticSchedulingService.SuggestLessonDays(firstDayOfWeek, weeklyLessonCount.Value);

        Console.WriteLine($"[ROTATION DEBUG] Allowed Days: {string.Join(", ", allowedDays)}");
        Console.WriteLine($"[ROTATION DEBUG] Is {appointmentDayOfWeek} in allowed days? {allowedDays.Contains(appointmentDayOfWeek)}");

        // Check if the appointment day is in the allowed days
        return allowedDays.Contains(appointmentDayOfWeek);
    }

    /// <summary>
    /// Gets the suggested lesson days for a customer based on their first appointment and package.
    /// This is used to inform the user which days they can book appointments.
    /// Requirement 12.3: WHEN displaying available randevu slots THEN the System SHALL highlight 
    /// only the days that match the müşteri's assigned ders günleri pattern
    /// </summary>
    public async Task<List<DayOfWeek>> GetSuggestedLessonDaysAsync(int customerId, DateTime weekDate)
    {
        // Get customer's active package to determine weekly lesson count
        var weeklyLessonCount = await _customerRepository.GetActivePackageWeeklyLessonCountAsync(customerId);
        if (weeklyLessonCount == null || (weeklyLessonCount.Value != 2 && weeklyLessonCount.Value != 3))
        {
            // Return all days if no package or not a 2/3-day package
            return Enum.GetValues<DayOfWeek>().ToList();
        }

        // Get the start of the week
        var weekStart = GetWeekStart(weekDate);
        var weekEnd = weekStart.AddDays(7);

        // Get customer's existing appointments for this week
        var weeklyAppointments = await _appointmentRepository.GetAppointmentsByCustomerAndDateRangeAsync(
            customerId, weekStart, weekEnd, excludeCompensation: true);

        // If no appointments yet, return all days (pattern not established)
        if (!weeklyAppointments.Any())
        {
            return Enum.GetValues<DayOfWeek>().ToList();
        }

        // Get the first appointment day to determine the rotation pattern
        var firstAppointment = weeklyAppointments.OrderBy(a => a.DateTime).First();
        var firstDayOfWeek = firstAppointment.DateTime.DayOfWeek;

        // Return the allowed lesson days based on the pattern
        return _automaticSchedulingService.SuggestLessonDays(firstDayOfWeek, weeklyLessonCount.Value);
    }

    /// <summary>
    /// Gets the start of the week (Monday) for a given date.
    /// Requirement 11.3: WHEN calculating weekly randevu count THEN the System SHALL use Monday as the start of the week
    /// </summary>
    private DateTime GetWeekStart(DateTime date)
    {
        var dayOfWeek = (int)date.DayOfWeek;
        // In .NET, Sunday = 0, Monday = 1, ..., Saturday = 6
        // We want Monday as the start of the week
        var daysToSubtract = dayOfWeek == 0 ? 6 : dayOfWeek - 1;
        return date.Date.AddDays(-daysToSubtract);
    }
}
