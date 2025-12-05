using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface IEmailReminderRepository : IRepository<EmailReminder>
{
    Task<IEnumerable<EmailReminder>> GetPendingRemindersAsync(DateTime currentTime);
    Task<EmailReminder?> GetByAppointmentIdAsync(int appointmentId);
    Task<IEnumerable<EmailReminder>> GetReminderHistoryAsync(int tenantId, DateTime startDate, DateTime endDate);
}
