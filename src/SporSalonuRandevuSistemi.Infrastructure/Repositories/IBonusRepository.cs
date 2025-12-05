using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface IBonusRepository : IRepository<Bonus>
{
    Task<IEnumerable<Bonus>> GetTrainerBonusesAsync(int trainerId, DateTime startDate, DateTime endDate);
    Task<decimal> GetTotalBonusAmountAsync(int trainerId, DateTime startDate, DateTime endDate);
    Task<IEnumerable<Bonus>> GetUnpaidBonusesAsync(int trainerId);
    Task<Bonus?> GetByAppointmentIdAsync(int appointmentId);
}
