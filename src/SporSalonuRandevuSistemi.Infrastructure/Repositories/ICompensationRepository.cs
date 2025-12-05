using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface ICompensationRepository : IRepository<CompensationCredit>
{
    Task<IEnumerable<CompensationCredit>> GetActiveCreditsAsync(int customerId);
    Task<int> GetActiveCreditCountAsync(int customerId);
    Task<CompensationCredit?> GetOldestAvailableCreditAsync(int customerId);
}
