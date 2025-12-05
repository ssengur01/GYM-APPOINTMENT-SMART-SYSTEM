using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class BonusRuleService : IBonusRuleService
{
    private readonly IBonusRuleRepository _bonusRuleRepository;
    private readonly IEducationPackageRepository _packageRepository;
    private readonly ApplicationDbContext _context;
    private readonly ITenantService _tenantService;

    public BonusRuleService(
        IBonusRuleRepository bonusRuleRepository,
        IEducationPackageRepository packageRepository,
        ApplicationDbContext context,
        ITenantService tenantService)
    {
        _bonusRuleRepository = bonusRuleRepository;
        _packageRepository = packageRepository;
        _context = context;
        _tenantService = tenantService;
    }

    public async Task<BonusRuleDto> CreateBonusRuleAsync(CreateBonusRuleDto dto)
    {
        var tenantId = _tenantService.GetCurrentTenantId();

        // Validate education package if specified
        if (dto.EducationPackageId.HasValue)
        {
            var package = await _packageRepository.GetByIdAsync(dto.EducationPackageId.Value);
            if (package == null)
            {
                throw new KeyNotFoundException($"Eğitim paketi bulunamadı: {dto.EducationPackageId.Value}");
            }
        }

        // Validate value based on calculation type
        if (dto.Value <= 0)
        {
            throw new ArgumentException("Prim değeri sıfırdan büyük olmalıdır.");
        }

        var bonusRule = new BonusRule
        {
            TenantId = tenantId,
            Name = dto.Name,
            CalculationType = dto.CalculationType,
            Value = dto.Value,
            EducationPackageId = dto.EducationPackageId,
            IsActive = true
        };

        var created = await _bonusRuleRepository.AddAsync(bonusRule);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        var result = await _bonusRuleRepository.GetByIdWithPackageAsync(created.Id);
        return MapToDto(result!);
    }

    public async Task<BonusRuleDto> GetBonusRuleByIdAsync(int id)
    {
        var bonusRule = await _bonusRuleRepository.GetByIdWithPackageAsync(id);
        if (bonusRule == null)
        {
            throw new KeyNotFoundException($"Prim kuralı bulunamadı: {id}");
        }

        return MapToDto(bonusRule);
    }

    public async Task<List<BonusRuleDto>> GetAllBonusRulesAsync()
    {
        var bonusRules = await _bonusRuleRepository.GetAllAsync();
        return bonusRules.Select(MapToDto).ToList();
    }

    public async Task<List<BonusRuleDto>> GetActiveBonusRulesAsync()
    {
        var bonusRules = await _bonusRuleRepository.GetActiveRulesAsync();
        return bonusRules.Select(MapToDto).ToList();
    }

    public async Task<BonusRuleDto> UpdateBonusRuleAsync(UpdateBonusRuleDto dto)
    {
        var bonusRule = await _bonusRuleRepository.GetByIdAsync(dto.Id);
        if (bonusRule == null)
        {
            throw new KeyNotFoundException($"Prim kuralı bulunamadı: {dto.Id}");
        }

        // Validate education package if specified
        if (dto.EducationPackageId.HasValue)
        {
            var package = await _packageRepository.GetByIdAsync(dto.EducationPackageId.Value);
            if (package == null)
            {
                throw new KeyNotFoundException($"Eğitim paketi bulunamadı: {dto.EducationPackageId.Value}");
            }
        }

        // Validate value based on calculation type
        if (dto.Value <= 0)
        {
            throw new ArgumentException("Prim değeri sıfırdan büyük olmalıdır.");
        }

        bonusRule.Name = dto.Name;
        bonusRule.CalculationType = dto.CalculationType;
        bonusRule.Value = dto.Value;
        bonusRule.EducationPackageId = dto.EducationPackageId;
        bonusRule.IsActive = dto.IsActive;

        await _bonusRuleRepository.UpdateAsync(bonusRule);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        var result = await _bonusRuleRepository.GetByIdWithPackageAsync(bonusRule.Id);
        return MapToDto(result!);
    }

    public async Task<bool> DeleteBonusRuleAsync(int id)
    {
        var bonusRule = await _bonusRuleRepository.GetByIdAsync(id);
        if (bonusRule == null)
        {
            return false;
        }

        // Check if bonus rule has been used in any bonus calculations
        var hasUsedBonuses = await _context.Bonuses.AnyAsync(b => b.BonusRuleId == id);
        if (hasUsedBonuses)
        {
            throw new InvalidOperationException("Kullanılmış prim kuralı silinemez. Pasif hale getirebilirsiniz.");
        }

        await _bonusRuleRepository.DeleteAsync(bonusRule);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<BonusRuleDto>> GetBonusRulesByPackageIdAsync(int packageId)
    {
        var bonusRules = await _bonusRuleRepository.GetRulesByPackageIdAsync(packageId);
        return bonusRules.Select(MapToDto).ToList();
    }

    public async Task<BonusRuleDto?> GetDefaultBonusRuleAsync()
    {
        var bonusRule = await _bonusRuleRepository.GetDefaultRuleAsync();
        return bonusRule != null ? MapToDto(bonusRule) : null;
    }

    private static BonusRuleDto MapToDto(BonusRule bonusRule)
    {
        return new BonusRuleDto
        {
            Id = bonusRule.Id,
            TenantId = bonusRule.TenantId,
            Name = bonusRule.Name,
            CalculationType = bonusRule.CalculationType,
            Value = bonusRule.Value,
            EducationPackageId = bonusRule.EducationPackageId,
            EducationPackageName = bonusRule.EducationPackage?.Name,
            IsActive = bonusRule.IsActive
        };
    }
}
