using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface ITenantManagementService
{
    Task<TenantDto> CreateTenantAsync(CreateTenantDto dto);
    Task<TenantDto> UpdateTenantAsync(UpdateTenantDto dto);
    Task<TenantDto> GetTenantByIdAsync(int tenantId);
    Task<List<TenantDto>> GetAllTenantsAsync();
    Task<bool> ActivateTenantAsync(int tenantId);
    Task<bool> DeactivateTenantAsync(int tenantId);
    Task<User> AssignAdminAsync(AssignAdminDto dto);
    Task<AdminCredentialsDto?> GetAdminCredentialsAsync(int tenantId);
    Task<bool> IsTenantActiveAsync(int tenantId);
}
