using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface IEducationPackageRepository : IRepository<EducationPackage>
{
    Task<IEnumerable<EducationPackage>> GetActivePackagesAsync();
    Task<EducationPackage?> GetByIdWithCustomerPackagesAsync(int id);
    Task<bool> HasActiveCustomerPackagesAsync(int packageId);
}
