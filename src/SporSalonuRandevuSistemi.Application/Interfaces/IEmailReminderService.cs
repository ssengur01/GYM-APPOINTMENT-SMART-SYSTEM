using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IEmailReminderService
{
    Task CreateReminderForAppointmentAsync(int appointmentId);
    Task CancelReminderForAppointmentAsync(int appointmentId);
    Task<IEnumerable<EmailReminderDto>> GetReminderHistoryAsync(DateTime startDate, DateTime endDate);
    Task<EmailReminderDto?> GetReminderByIdAsync(int id);
}
