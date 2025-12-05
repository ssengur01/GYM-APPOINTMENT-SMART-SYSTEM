using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IEmailSettingsService
{
    Task<TenantEmailSettingsDto?> GetSettingsAsync();
    Task<TenantEmailSettingsDto> SaveSettingsAsync(SaveEmailSettingsDto dto);
    Task<bool> TestConnectionAsync();
    Task<bool> DeleteSettingsAsync();
}
