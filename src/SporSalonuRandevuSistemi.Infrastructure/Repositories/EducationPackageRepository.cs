using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class EducationPackageRepository : Repository<EducationPackage>, IEducationPackageRepository
{
    public EducationPackageRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<EducationPackage>> GetActivePackagesAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync();
    }

    public async Task<EducationPackage?> GetByIdWithCustomerPackagesAsync(int id)
    {
        // Note: Not using AsNoTracking() as this may be used for updates
        // Using AsSplitQuery() to avoid cartesian explosion with collection includes
        return await _dbSet
            .AsSplitQuery()
            .Include(p => p.CustomerPackages)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> HasActiveCustomerPackagesAsync(int packageId)
    {
        // Remove unnecessary Include - we only need to check existence
        return await _context.CustomerPackages
            .AsNoTracking()
            .AnyAsync(cp => cp.EducationPackageId == packageId && 
                           cp.IsActive &&
                           cp.EndDate >= DateTime.UtcNow &&
                           cp.Customer.IsActive); // Müşteri de aktif olmalı
    }
}
