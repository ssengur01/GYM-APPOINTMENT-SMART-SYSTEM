using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface IShiftRepository : IRepository<ShiftDefinition>
{
    Task<IEnumerable<ShiftAssignment>> GetTrainerShiftsAsync(int trainerId, DateTime startDate, DateTime endDate);
    Task<ShiftAssignment?> GetTrainerShiftForDateAsync(int trainerId, DateTime date);
    Task<ShiftAssignment?> GetShiftAssignmentByIdAsync(int id);
    Task<ShiftAssignment> CreateShiftAssignmentAsync(ShiftAssignment assignment);
    Task<ShiftAssignment> UpdateShiftAssignmentAsync(ShiftAssignment assignment);
    Task<bool> HasActiveAssignmentsAsync(int shiftDefinitionId);
    Task AddShiftAssignmentAsync(ShiftAssignment assignment);
    Task<IEnumerable<ShiftAssignment>> AddShiftAssignmentsAsync(IEnumerable<ShiftAssignment> assignments);
    Task<bool> DeleteShiftAssignmentAsync(int id);
    Task<List<ShiftDefinition>> GetAllShiftDefinitionsAsync(int tenantId);
    Task DeleteMonthlyAssignmentsAsync(int trainerId, int year, int month);
    Task<IEnumerable<ShiftAssignment>> BulkInsertAssignmentsAsync(IEnumerable<ShiftAssignment> assignments);
    Task<Trainer?> GetTrainerByIdAsync(int trainerId);
    Task<ShiftDefinition?> GetShiftDefinitionByIdAsync(int shiftDefinitionId);
}
