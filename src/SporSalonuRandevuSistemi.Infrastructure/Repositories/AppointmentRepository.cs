using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
{
    public AppointmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Appointment?> GetByIdWithDetailsAsync(int id)
    {
        return await _dbSet
            .AsNoTracking()
            .AsSplitQuery() // Use split query to avoid cartesian explosion with multiple includes
            .Include(a => a.Customer)
            .Include(a => a.Trainer)
            .Include(a => a.Room)
            .Include(a => a.CompensationCredit)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<Appointment>> GetAppointmentsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .AsNoTracking()
            .AsSplitQuery() // Use split query to avoid cartesian explosion with multiple includes
            .Include(a => a.Customer)
            .Include(a => a.Trainer)
            .Include(a => a.Room)
            .Where(a => a.DateTime >= startDate && a.DateTime <= endDate)
            .OrderBy(a => a.DateTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetCustomerAppointmentsForWeekAsync(int customerId, DateTime weekStart)
    {
        var weekEnd = weekStart.AddDays(7);
        return await _dbSet
            .AsNoTracking()
            .Where(a => a.CustomerId == customerId &&
                       a.DateTime >= weekStart &&
                       a.DateTime < weekEnd &&
                       a.Status == AppointmentStatus.Scheduled)
            .ToListAsync();
    }

    public async Task<int> GetWeeklyAppointmentCountAsync(int customerId, DateTime weekStart)
    {
        var weekEnd = weekStart.AddDays(7);
        return await _dbSet
            .AsNoTracking()
            .CountAsync(a => a.CustomerId == customerId &&
                           a.DateTime >= weekStart &&
                           a.DateTime < weekEnd &&
                           a.Status == AppointmentStatus.Scheduled &&
                           !a.IsCompensation);
    }

    public async Task<IEnumerable<Appointment>> GetTrainerAppointmentsAsync(int trainerId, DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);
        
        return await _dbSet
            .AsNoTracking()
            .AsSplitQuery() // Use split query to avoid cartesian explosion with multiple includes
            .Include(a => a.Customer)
            .Include(a => a.Room)
            .Where(a => a.TrainerId == trainerId &&
                       a.DateTime >= startOfDay &&
                       a.DateTime < endOfDay)
            .OrderBy(a => a.DateTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetRoomAppointmentsAsync(int roomId, DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);
        
        return await _dbSet
            .AsNoTracking()
            .AsSplitQuery() // Use split query to avoid cartesian explosion with multiple includes
            .Include(a => a.Customer)
            .Include(a => a.Trainer)
            .Where(a => a.RoomId == roomId &&
                       a.DateTime >= startOfDay &&
                       a.DateTime < endOfDay)
            .OrderBy(a => a.DateTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetAppointmentsByCustomerAndDateRangeAsync(
        int customerId, 
        DateTime startDate, 
        DateTime endDate, 
        bool excludeCompensation = false)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(a => a.CustomerId == customerId &&
                       a.DateTime >= startDate &&
                       a.DateTime < endDate &&
                       a.Status == AppointmentStatus.Scheduled);

        if (excludeCompensation)
        {
            query = query.Where(a => !a.IsCompensation);
        }

        return await query
            .OrderBy(a => a.DateTime)
            .ToListAsync();
    }
}
