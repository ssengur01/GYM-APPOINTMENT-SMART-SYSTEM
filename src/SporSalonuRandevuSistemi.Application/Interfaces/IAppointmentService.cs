using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IAppointmentService
{
    /// <summary>
    /// Creates a new appointment with all validations.
    /// Requirements: 10.1, 10.2, 10.3, 10.4, 10.5
    /// </summary>
    Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto);
    
    /// <summary>
    /// Gets an appointment by ID with details.
    /// </summary>
    Task<AppointmentDto?> GetAppointmentByIdAsync(int id);
    
    /// <summary>
    /// Gets appointments within a date range.
    /// </summary>
    Task<IEnumerable<AppointmentDto>> GetAppointmentsByDateRangeAsync(DateTime startDate, DateTime endDate);
    
    /// <summary>
    /// Cancels an appointment and creates compensation credit.
    /// Requirements: 2.1, 2.2, 2.3, 2.4
    /// </summary>
    Task<CancelAppointmentResultDto> CancelAppointmentAsync(int appointmentId);
    
    /// <summary>
    /// Confirms attendance for an appointment.
    /// This triggers bonus calculation if duration >= 45 minutes.
    /// </summary>
    Task<bool> ConfirmAttendanceAsync(int appointmentId);
    
    /// <summary>
    /// Creates a telafi (compensation) appointment using a compensation credit.
    /// Requirements: 16.1, 16.2, 16.3, 16.4
    /// </summary>
    Task<AppointmentDto> CreateCompensationAppointmentAsync(CreateAppointmentDto dto);
    
    /// <summary>
    /// Marks an appointment as NoShow and creates a compensation credit.
    /// Requirement 15.1: Automatically creates telafi kredisi when müşteri misses a scheduled randevu
    /// </summary>
    Task<bool> MarkAsNoShowAsync(int appointmentId);
    
    /// <summary>
    /// Gets remaining weekly lessons for a customer based on their active package.
    /// </summary>
    Task<int> GetRemainingWeeklyLessonsAsync(int customerId);
    
    /// <summary>
    /// Gets trainer availability for a specific date and time.
    /// Returns list of trainers with their availability status and shift information.
    /// </summary>
    Task<List<TrainerAvailabilityDto>> GetTrainerAvailabilityAsync(DateTime dateTime);
}
