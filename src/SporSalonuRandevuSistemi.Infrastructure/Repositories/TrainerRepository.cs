using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class TrainerRepository : Repository<Trainer>, ITrainerRepository
{
    public TrainerRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Trainer?> GetByIdWithDetailsAsync(int id)
    {
        // Note: Not using AsNoTracking() as this may be used for updates
        // Using AsSplitQuery() to avoid cartesian explosion with collection includes
        return await _dbSet
            .AsSplitQuery()
            .Include(t => t.User)
            .Include(t => t.ShiftAssignments)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<Trainer>> GetActiveTrainersAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(t => t.IsActive)
            .ToListAsync();
    }

    public async Task<bool> HasActiveAppointmentsAsync(int trainerId)
    {
        return await _context.Appointments
            .AsNoTracking()
            .AnyAsync(a => a.TrainerId == trainerId && 
                          a.Status == AppointmentStatus.Scheduled);
    }
}
