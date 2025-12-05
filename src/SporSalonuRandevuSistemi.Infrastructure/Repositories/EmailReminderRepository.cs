using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class EmailReminderRepository : Repository<EmailReminder>, IEmailReminderRepository
{
    public EmailReminderRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<EmailReminder>> GetPendingRemindersAsync(DateTime currentTime)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(er => er.Status == EmailReminderStatus.Pending &&
                        er.ScheduledSendTime <= currentTime)
            .OrderBy(er => er.ScheduledSendTime)
            .ToListAsync();
    }

    public async Task<EmailReminder?> GetByAppointmentIdAsync(int appointmentId)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(er => er.AppointmentId == appointmentId);
    }

    public async Task<IEnumerable<EmailReminder>> GetReminderHistoryAsync(int tenantId, DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(er => er.TenantId == tenantId &&
                        er.CreatedAt >= startDate &&
                        er.CreatedAt <= endDate)
            .OrderByDescending(er => er.CreatedAt)
            .ToListAsync();
    }
}
