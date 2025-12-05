namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IAppointmentValidationService
{
    /// <summary>
    /// Validates that the trainer has an assigned shift for the specified date and time.
    /// Requirement 10.1
    /// </summary>
    Task<bool> ValidateTrainerShiftAsync(int trainerId, DateTime dateTime);
    
    /// <summary>
    /// Validates that the room capacity is not exceeded for the specified time slot.
    /// Requirement 10.2
    /// </summary>
    Task<bool> ValidateRoomCapacityAsync(int roomId, DateTime dateTime);
    
    /// <summary>
    /// Validates that the customer has an active education package assigned.
    /// Requirement 10.3
    /// </summary>
    Task<bool> ValidateCustomerPackageAsync(int customerId);
    
    /// <summary>
    /// Validates that the customer's weekly lesson limit is not exceeded.
    /// Requirements 10.5, 11.1, 11.2
    /// </summary>
    Task<bool> ValidateWeeklyLimitAsync(int customerId, DateTime appointmentDate, bool isCompensation = false);
    
    /// <summary>
    /// Validates that the appointment date does not exceed the package end date.
    /// Requirement 8.4
    /// </summary>
    Task<bool> ValidatePackageEndDateAsync(int customerId, DateTime appointmentDate);
    
    /// <summary>
    /// Gets the customer's remaining lesson rights for the current week.
    /// Requirement 11.4
    /// </summary>
    Task<int> GetRemainingWeeklyLessonsAsync(int customerId, DateTime weekDate);
    
    /// <summary>
    /// Validates that the appointment day matches the customer's weekly lesson day rotation pattern.
    /// Requirements 12.1, 12.2
    /// </summary>
    Task<bool> ValidateLessonDayRotationAsync(int customerId, DateTime appointmentDate, bool isCompensation = false);
    
    /// <summary>
    /// Gets the suggested lesson days for a customer based on their first appointment and package.
    /// Requirement 12.3
    /// </summary>
    Task<List<DayOfWeek>> GetSuggestedLessonDaysAsync(int customerId, DateTime weekDate);
}
