using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class ShiftDefinitionService : IShiftDefinitionService
{
    private readonly IShiftRepository _shiftRepository;
    private readonly ITenantService _tenantService;
    private readonly ICacheService _cacheService;
    private const string AllShiftDefinitionsCacheKey = "shift-definitions-all";

    public ShiftDefinitionService(
        IShiftRepository shiftRepository, 
        ITenantService tenantService,
        ICacheService cacheService)
    {
        _shiftRepository = shiftRepository;
        _tenantService = tenantService;
        _cacheService = cacheService;
    }

    public async Task<ShiftDefinitionDto> CreateShiftDefinitionAsync(CreateShiftDefinitionDto dto)
    {
        // Requirement 6.2: Validate that start time is before end time
        if (dto.StartTime >= dto.EndTime)
        {
            throw new ArgumentException("Başlangıç saati bitiş saatinden önce olmalıdır");
        }

        var tenantId = _tenantService.GetCurrentTenantId();

        var shiftDefinition = new ShiftDefinition
        {
            TenantId = tenantId,
            Name = dto.Name,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime
        };

        var created = await _shiftRepository.AddAsync(shiftDefinition);

        // Invalidate cache after creating a new shift definition
        _cacheService.Remove(AllShiftDefinitionsCacheKey);

        return MapToDto(created);
    }

    public async Task<ShiftDefinitionDto?> GetShiftDefinitionByIdAsync(int id)
    {
        var shiftDefinition = await _shiftRepository.GetByIdAsync(id);
        return shiftDefinition != null ? MapToDto(shiftDefinition) : null;
    }

    public async Task<IEnumerable<ShiftDefinitionDto>> GetAllShiftDefinitionsAsync()
    {
        // Cache all shift definitions for 30 minutes
        var shiftDefinitions = await _cacheService.GetOrSetAsync(
            AllShiftDefinitionsCacheKey,
            async () =>
            {
                var allShiftDefinitions = await _shiftRepository.GetAllAsync();
                return allShiftDefinitions.Select(MapToDto).ToList();
            },
            TimeSpan.FromMinutes(30));

        return shiftDefinitions ?? new List<ShiftDefinitionDto>();
    }

    public async Task<ShiftDefinitionDto> UpdateShiftDefinitionAsync(int id, UpdateShiftDefinitionDto dto)
    {
        // Requirement 6.2: Validate that start time is before end time
        if (dto.StartTime >= dto.EndTime)
        {
            throw new ArgumentException("Başlangıç saati bitiş saatinden önce olmalıdır");
        }

        var shiftDefinition = await _shiftRepository.GetByIdAsync(id);
        if (shiftDefinition == null)
        {
            throw new KeyNotFoundException($"Vardiya tanımı bulunamadı: {id}");
        }

        shiftDefinition.Name = dto.Name;
        shiftDefinition.StartTime = dto.StartTime;
        shiftDefinition.EndTime = dto.EndTime;

        await _shiftRepository.UpdateAsync(shiftDefinition);

        // Invalidate cache after updating a shift definition
        _cacheService.Remove(AllShiftDefinitionsCacheKey);

        return MapToDto(shiftDefinition);
    }

    public async Task<bool> DeleteShiftDefinitionAsync(int id)
    {
        // Requirement 6.4: Check for existing assignments before deletion
        var hasActiveAssignments = await _shiftRepository.HasActiveAssignmentsAsync(id);
        if (hasActiveAssignments)
        {
            throw new InvalidOperationException("Aktif vardiya atamaları olan vardiya tanımı silinemez");
        }

        var shiftDefinition = await _shiftRepository.GetByIdAsync(id);
        if (shiftDefinition == null)
        {
            return false;
        }

        await _shiftRepository.DeleteAsync(shiftDefinition);

        // Invalidate cache after deleting a shift definition
        _cacheService.Remove(AllShiftDefinitionsCacheKey);

        return true;
    }

    private static ShiftDefinitionDto MapToDto(ShiftDefinition entity)
    {
        return new ShiftDefinitionDto
        {
            Id = entity.Id,
            TenantId = entity.TenantId,
            Name = entity.Name,
            StartTime = entity.StartTime,
            EndTime = entity.EndTime
        };
    }
}
