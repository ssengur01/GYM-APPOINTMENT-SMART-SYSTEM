using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface ITenantService
{
    int GetCurrentTenantId();
    void SetCurrentTenantId(int tenantId);
    Task<Tenant?> GetCurrentTenantAsync();
}
