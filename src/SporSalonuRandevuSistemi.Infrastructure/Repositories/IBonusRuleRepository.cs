using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface IBonusRuleRepository : IRepository<BonusRule>
{
    Task<IEnumerable<BonusRule>> GetActiveRulesAsync();
    Task<BonusRule?> GetByIdWithPackageAsync(int id);
    Task<IEnumerable<BonusRule>> GetRulesByPackageIdAsync(int packageId);
    Task<BonusRule?> GetDefaultRuleAsync();
    Task<BonusRule?> GetActiveRuleByPackageIdAsync(int packageId);
}
