using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface IEmailSettingsRepository
{
    Task<TenantEmailSettings?> GetByTenantIdAsync(int tenantId);
    Task<TenantEmailSettings> CreateAsync(TenantEmailSettings settings);
    Task<TenantEmailSettings> UpdateAsync(TenantEmailSettings settings);
    Task<bool> DeleteAsync(int tenantId);
}
