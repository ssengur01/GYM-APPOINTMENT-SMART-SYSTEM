using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface ITenantRepository : IRepository<Tenant>
{
    Task<Tenant?> GetByIdWithUsersAsync(int id);
    Task<bool> IsActiveAsync(int id);
}
