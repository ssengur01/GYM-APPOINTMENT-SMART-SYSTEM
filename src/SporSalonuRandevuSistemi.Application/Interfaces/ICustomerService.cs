using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface ICustomerService
{
    Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto dto);
    Task<CustomerDto> GetCustomerByIdAsync(int id);
    Task<CustomerDto?> GetCustomerByUserIdAsync(int userId);
    Task<List<CustomerDto>> GetAllCustomersAsync();
    Task<List<CustomerDto>> GetActiveCustomersAsync();
    Task<CustomerDto> UpdateCustomerAsync(UpdateCustomerDto dto);
    Task<bool> DeleteCustomerAsync(int id);
    Task<bool> HasActivePackageAsync(int customerId);
    Task<List<ExpiringPackageDto>> GetExpiringPackagesAsync(int daysThreshold = 7);
    Task<bool> ConfirmPackageExpirationAsync(int customerPackageId);
    Task<ExtendPackageResultDto?> ExtendPackageAsync(int customerPackageId, int educationPackageId);
}
