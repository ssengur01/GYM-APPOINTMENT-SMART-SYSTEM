using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface ITrainerRepository : IRepository<Trainer>
{
    Task<Trainer?> GetByIdWithDetailsAsync(int id);
    Task<IEnumerable<Trainer>> GetActiveTrainersAsync();
    Task<bool> HasActiveAppointmentsAsync(int trainerId);
}
