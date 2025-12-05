using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IEducationPackageService
{
    // Package CRUD operations
    Task<EducationPackageDto> CreatePackageAsync(CreateEducationPackageDto dto);
    Task<EducationPackageDto> GetPackageByIdAsync(int id);
    Task<List<EducationPackageDto>> GetAllPackagesAsync();
    Task<List<EducationPackageDto>> GetActivePackagesAsync();
    Task<EducationPackageDto> UpdatePackageAsync(UpdateEducationPackageDto dto);
    Task<bool> DeletePackageAsync(int id);
    
    // Package assignment to customers
    Task<CustomerPackageDto> AssignPackageToCustomerAsync(AssignPackageToCustomerDto dto);
    Task<CustomerPackageDto?> GetActiveCustomerPackageAsync(int customerId);
    Task<List<CustomerPackageDto>> GetCustomerPackageHistoryAsync(int customerId);
    Task<bool> DeactivateCustomerPackageAsync(int customerPackageId);
    Task<bool> ActivateCustomerPackageAsync(int customerPackageId);
    Task<bool> DeleteCustomerPackageAsync(int customerPackageId);
}
