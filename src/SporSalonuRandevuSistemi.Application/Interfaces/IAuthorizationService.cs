using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IAuthorizationService
{
    Task<bool> CanAccessResourceAsync(int userId, string resource, string action);
    Task<bool> IsInRoleAsync(int userId, UserRole role);
    Task<bool> CanAccessTenantDataAsync(int userId, int tenantId);
    Task<bool> CanAccessTrainerDataAsync(int userId, int trainerId);
    Task<bool> CanAccessCustomerDataAsync(int userId, int customerId);
}
