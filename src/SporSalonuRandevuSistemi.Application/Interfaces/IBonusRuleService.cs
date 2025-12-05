using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IBonusRuleService
{
    // Bonus rule CRUD operations
    Task<BonusRuleDto> CreateBonusRuleAsync(CreateBonusRuleDto dto);
    Task<BonusRuleDto> GetBonusRuleByIdAsync(int id);
    Task<List<BonusRuleDto>> GetAllBonusRulesAsync();
    Task<List<BonusRuleDto>> GetActiveBonusRulesAsync();
    Task<BonusRuleDto> UpdateBonusRuleAsync(UpdateBonusRuleDto dto);
    Task<bool> DeleteBonusRuleAsync(int id);
    
    // Query methods
    Task<List<BonusRuleDto>> GetBonusRulesByPackageIdAsync(int packageId);
    Task<BonusRuleDto?> GetDefaultBonusRuleAsync();
}
