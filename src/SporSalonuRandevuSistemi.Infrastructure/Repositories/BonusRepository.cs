using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class BonusRepository : Repository<Bonus>, IBonusRepository
{
    public BonusRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Bonus>> GetTrainerBonusesAsync(int trainerId, DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .AsNoTracking()
            .AsSplitQuery() // Use split query to avoid cartesian explosion with multiple includes
            .Include(b => b.Appointment)
                .ThenInclude(a => a.Customer)
            .Include(b => b.BonusRule)
            .Where(b => b.TrainerId == trainerId &&
                       b.CalculatedAt >= startDate &&
                       b.CalculatedAt <= endDate)
            .OrderBy(b => b.CalculatedAt)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalBonusAmountAsync(int trainerId, DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(b => b.TrainerId == trainerId &&
                       b.CalculatedAt >= startDate &&
                       b.CalculatedAt <= endDate)
            .SumAsync(b => b.Amount);
    }

    public async Task<IEnumerable<Bonus>> GetUnpaidBonusesAsync(int trainerId)
    {
        return await _dbSet
            .AsNoTracking()
            .AsSplitQuery() // Use split query to avoid cartesian explosion with multiple includes
            .Include(b => b.Appointment)
            .Include(b => b.BonusRule)
            .Where(b => b.TrainerId == trainerId && !b.IsPaid)
            .OrderBy(b => b.CalculatedAt)
            .ToListAsync();
    }

    public async Task<Bonus?> GetByAppointmentIdAsync(int appointmentId)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.AppointmentId == appointmentId);
    }
}
