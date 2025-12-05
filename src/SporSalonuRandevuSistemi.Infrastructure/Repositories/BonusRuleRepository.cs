using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class BonusRuleRepository : Repository<BonusRule>, IBonusRuleRepository
{
    public BonusRuleRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<BonusRule>> GetActiveRulesAsync()
    {
        // Single include, no need for AsSplitQuery()
        return await _dbSet
            .AsNoTracking()
            .Include(br => br.EducationPackage)
            .Where(br => br.IsActive)
            .OrderBy(br => br.Name)
            .ToListAsync();
    }

    public async Task<BonusRule?> GetByIdWithPackageAsync(int id)
    {
        // Note: Not using AsNoTracking() as this may be used for updates
        // Single include, no need for AsSplitQuery()
        return await _dbSet
            .Include(br => br.EducationPackage)
            .FirstOrDefaultAsync(br => br.Id == id);
    }

    public async Task<IEnumerable<BonusRule>> GetRulesByPackageIdAsync(int packageId)
    {
        // Single include, no need for AsSplitQuery()
        return await _dbSet
            .AsNoTracking()
            .Include(br => br.EducationPackage)
            .Where(br => br.EducationPackageId == packageId && br.IsActive)
            .ToListAsync();
    }

    public async Task<BonusRule?> GetDefaultRuleAsync()
    {
        // Default rule is one without a specific package assignment
        return await _dbSet
            .AsNoTracking()
            .Where(br => br.EducationPackageId == null && br.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<BonusRule?> GetActiveRuleByPackageIdAsync(int packageId)
    {
        // Single include, no need for AsSplitQuery()
        return await _dbSet
            .AsNoTracking()
            .Include(br => br.EducationPackage)
            .Where(br => br.EducationPackageId == packageId && br.IsActive)
            .FirstOrDefaultAsync();
    }
}
