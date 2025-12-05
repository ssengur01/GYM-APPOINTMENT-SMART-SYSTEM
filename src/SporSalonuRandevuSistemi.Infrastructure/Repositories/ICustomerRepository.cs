using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByIdWithPackagesAsync(int id);
    Task<IEnumerable<Customer>> GetActiveCustomersAsync();
    Task<bool> HasActiveAppointmentsAsync(int customerId);
    Task<CustomerPackage?> GetActivePackageAsync(int customerId);
    Task<int?> GetActivePackageWeeklyLessonCountAsync(int customerId);
    Task<DateTime?> GetActivePackageEndDateAsync(int customerId);
}
