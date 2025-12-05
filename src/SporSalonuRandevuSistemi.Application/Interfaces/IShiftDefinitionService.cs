using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IShiftDefinitionService
{
    Task<ShiftDefinitionDto> CreateShiftDefinitionAsync(CreateShiftDefinitionDto dto);
    Task<ShiftDefinitionDto?> GetShiftDefinitionByIdAsync(int id);
    Task<IEnumerable<ShiftDefinitionDto>> GetAllShiftDefinitionsAsync();
    Task<ShiftDefinitionDto> UpdateShiftDefinitionAsync(int id, UpdateShiftDefinitionDto dto);
    Task<bool> DeleteShiftDefinitionAsync(int id);
}
