using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class ShiftRepository : Repository<ShiftDefinition>, IShiftRepository
{
    public ShiftRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ShiftAssignment>> GetTrainerShiftsAsync(int trainerId, DateTime startDate, DateTime endDate)
    {
        // Single include, no need for AsSplitQuery()
        return await _context.ShiftAssignments
            .AsNoTracking()
            .Include(sa => sa.ShiftDefinition)
            .Where(sa => sa.TrainerId == trainerId &&
                        sa.Date >= startDate &&
                        sa.Date <= endDate)
            .OrderBy(sa => sa.Date)
            .ToListAsync();
    }

    public async Task<ShiftAssignment?> GetTrainerShiftForDateAsync(int trainerId, DateTime date)
    {
        // Single include, no need for AsSplitQuery()
        return await _context.ShiftAssignments
            .AsNoTracking()
            .Include(sa => sa.ShiftDefinition)
            .FirstOrDefaultAsync(sa => sa.TrainerId == trainerId &&
                                      sa.Date.Date == date.Date);
    }

    public async Task<bool> HasActiveAssignmentsAsync(int shiftDefinitionId)
    {
        return await _context.ShiftAssignments
            .AsNoTracking()
            .AnyAsync(sa => sa.ShiftDefinitionId == shiftDefinitionId &&
                           sa.Date >= DateTime.UtcNow.Date);
    }

    public async Task AddShiftAssignmentAsync(ShiftAssignment assignment)
    {
        await _context.ShiftAssignments.AddAsync(assignment);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<ShiftAssignment>> AddShiftAssignmentsAsync(IEnumerable<ShiftAssignment> assignments)
    {
        await _context.ShiftAssignments.AddRangeAsync(assignments);
        await _context.SaveChangesAsync();
        return assignments;
    }

    public async Task<bool> DeleteShiftAssignmentAsync(int id)
    {
        var assignment = await _context.ShiftAssignments.FindAsync(id);
        if (assignment == null)
            return false;

        _context.ShiftAssignments.Remove(assignment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<ShiftDefinition>> GetAllShiftDefinitionsAsync(int tenantId)
    {
        return await _context.ShiftDefinitions
            .AsNoTracking()
            .Where(sd => sd.TenantId == tenantId)
            .OrderBy(sd => sd.Id)
            .ToListAsync();
    }

    public async Task DeleteMonthlyAssignmentsAsync(int trainerId, int year, int month)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var assignmentsToDelete = await _context.ShiftAssignments
            .Where(sa => sa.TrainerId == trainerId &&
                        sa.Date >= startDate &&
                        sa.Date <= endDate)
            .ToListAsync();

        if (assignmentsToDelete.Any())
        {
            _context.ShiftAssignments.RemoveRange(assignmentsToDelete);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<ShiftAssignment>> BulkInsertAssignmentsAsync(IEnumerable<ShiftAssignment> assignments)
    {
        var assignmentList = assignments.ToList();
        if (assignmentList.Any())
        {
            await _context.ShiftAssignments.AddRangeAsync(assignmentList);
            await _context.SaveChangesAsync();
        }
        return assignmentList;
    }

    public async Task<ShiftAssignment?> GetShiftAssignmentByIdAsync(int id)
    {
        return await _context.ShiftAssignments
            .AsNoTracking()
            .Include(sa => sa.ShiftDefinition)
            .Include(sa => sa.Trainer)
            .FirstOrDefaultAsync(sa => sa.Id == id);
    }

    public async Task<ShiftAssignment> CreateShiftAssignmentAsync(ShiftAssignment assignment)
    {
        await _context.ShiftAssignments.AddAsync(assignment);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        return await _context.ShiftAssignments
            .Include(sa => sa.ShiftDefinition)
            .Include(sa => sa.Trainer)
            .FirstAsync(sa => sa.Id == assignment.Id);
    }

    public async Task<ShiftAssignment> UpdateShiftAssignmentAsync(ShiftAssignment assignment)
    {
        _context.ShiftAssignments.Update(assignment);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        return await _context.ShiftAssignments
            .Include(sa => sa.ShiftDefinition)
            .Include(sa => sa.Trainer)
            .FirstAsync(sa => sa.Id == assignment.Id);
    }

    public async Task<Trainer?> GetTrainerByIdAsync(int trainerId)
    {
        return await _context.Trainers
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == trainerId);
    }

    public async Task<ShiftDefinition?> GetShiftDefinitionByIdAsync(int shiftDefinitionId)
    {
        return await _context.ShiftDefinitions
            .AsNoTracking()
            .FirstOrDefaultAsync(sd => sd.Id == shiftDefinitionId);
    }
}
