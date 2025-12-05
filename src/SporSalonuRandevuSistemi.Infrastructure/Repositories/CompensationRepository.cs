using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class CompensationRepository : Repository<CompensationCredit>, ICompensationRepository
{
    public CompensationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<CompensationCredit>> GetActiveCreditsAsync(int customerId)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(cc => cc.CustomerId == customerId &&
                        !cc.IsUsed &&
                        cc.ExpiresAt > DateTime.UtcNow)
            .OrderBy(cc => cc.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> GetActiveCreditCountAsync(int customerId)
    {
        return await _dbSet
            .AsNoTracking()
            .CountAsync(cc => cc.CustomerId == customerId &&
                            !cc.IsUsed &&
                            cc.ExpiresAt > DateTime.UtcNow);
    }

    public async Task<CompensationCredit?> GetOldestAvailableCreditAsync(int customerId)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(cc => cc.CustomerId == customerId &&
                        !cc.IsUsed &&
                        cc.ExpiresAt > DateTime.UtcNow)
            .OrderBy(cc => cc.CreatedAt)
            .FirstOrDefaultAsync();
    }
}
