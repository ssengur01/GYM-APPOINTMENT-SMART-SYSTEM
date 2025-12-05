using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class TenantRepository : Repository<Tenant>, ITenantRepository
{
    public TenantRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Tenant?> GetByIdWithUsersAsync(int id)
    {
        // Note: Not using AsNoTracking() as this may be used for updates
        // Using AsSplitQuery() to avoid cartesian explosion with collection includes
        return await _dbSet
            .AsSplitQuery()
            .Include(t => t.Users)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<bool> IsActiveAsync(int id)
    {
        // Use query projection instead of loading entire entity
        return await _dbSet
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => t.IsActive)
            .FirstOrDefaultAsync();
    }
}
