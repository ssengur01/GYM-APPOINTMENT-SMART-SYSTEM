using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IShiftAssignmentService
{
    Task<IEnumerable<ShiftAssignmentDto>> AssignMonthlyShiftsAsync(AssignMonthlyShiftsDto dto);
    Task<ShiftAssignmentDto> CreateShiftAssignmentAsync(CreateShiftAssignmentDto dto);
    Task<ShiftAssignmentDto?> UpdateShiftAssignmentAsync(int id, UpdateShiftAssignmentDto dto);
    Task<ShiftAssignmentDto?> GetShiftAssignmentByIdAsync(int id);
    Task<IEnumerable<ShiftAssignmentDto>> GetTrainerShiftsAsync(int trainerId, DateTime startDate, DateTime endDate);
    Task<ShiftAssignmentDto?> GetTrainerShiftForDateAsync(int trainerId, DateTime date);
    Task<bool> DeleteShiftAssignmentAsync(int id);
}
