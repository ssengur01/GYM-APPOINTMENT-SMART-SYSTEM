using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IShiftRotationService
{
    Task<IEnumerable<ShiftAssignment>> GenerateMonthlyRotationAsync(
        int trainerId, 
        int year, 
        int month, 
        bool useRotation = false, 
        int? startingShiftId = null);
    List<DateTime> GetWorkingDaysInMonth(int year, int month, List<DateTime> holidays);
}
