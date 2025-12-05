using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class EducationPackageService : IEducationPackageService
{
    private readonly IEducationPackageRepository _packageRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ApplicationDbContext _context;
    private readonly ITenantService _tenantService;
    private readonly ICacheService _cacheService;
    private const string ActivePackagesCacheKey = "education-packages-active";

    public EducationPackageService(
        IEducationPackageRepository packageRepository,
        ICustomerRepository customerRepository,
        ApplicationDbContext context,
        ITenantService tenantService,
        ICacheService cacheService)
    {
        _packageRepository = packageRepository;
        _customerRepository = customerRepository;
        _context = context;
        _tenantService = tenantService;
        _cacheService = cacheService;
    }

    public async Task<EducationPackageDto> CreatePackageAsync(CreateEducationPackageDto dto)
    {
        var tenantId = _tenantService.GetCurrentTenantId();

        var package = new EducationPackage
        {
            TenantId = tenantId,
            Name = dto.Name,
            WeeklyLessonCount = dto.WeeklyLessonCount,
            HourlyRate = dto.HourlyRate,
            DurationDays = dto.DurationDays,
            IsActive = true
        };

        var created = await _packageRepository.AddAsync(package);
        await _context.SaveChangesAsync();

        // Invalidate cache after creating a new package
        _cacheService.Remove(ActivePackagesCacheKey);

        return MapToDto(created);
    }

    public async Task<EducationPackageDto> GetPackageByIdAsync(int id)
    {
        var package = await _packageRepository.GetByIdAsync(id);
        if (package == null)
        {
            throw new KeyNotFoundException($"Eğitim paketi bulunamadı: {id}");
        }

        return MapToDto(package);
    }

    public async Task<List<EducationPackageDto>> GetAllPackagesAsync()
    {
        var packages = await _packageRepository.GetAllAsync();
        return packages.Select(MapToDto).ToList();
    }

    public async Task<List<EducationPackageDto>> GetActivePackagesAsync()
    {
        // Cache active packages for 5 minutes
        var packages = await _cacheService.GetOrSetAsync(
            ActivePackagesCacheKey,
            async () =>
            {
                var activePackages = await _packageRepository.GetActivePackagesAsync();
                return activePackages.Select(MapToDto).ToList();
            },
            TimeSpan.FromMinutes(5));

        return packages ?? new List<EducationPackageDto>();
    }

    public async Task<EducationPackageDto> UpdatePackageAsync(UpdateEducationPackageDto dto)
    {
        var package = await _packageRepository.GetByIdAsync(dto.Id);
        if (package == null)
        {
            throw new KeyNotFoundException($"Eğitim paketi bulunamadı: {dto.Id}");
        }

        package.Name = dto.Name;
        package.WeeklyLessonCount = dto.WeeklyLessonCount;
        package.HourlyRate = dto.HourlyRate;
        package.DurationDays = dto.DurationDays;
        package.IsActive = dto.IsActive;

        await _packageRepository.UpdateAsync(package);
        await _context.SaveChangesAsync();

        // Invalidate cache after updating a package
        _cacheService.Remove(ActivePackagesCacheKey);

        return MapToDto(package);
    }

    public async Task<bool> DeletePackageAsync(int id)
    {
        var package = await _packageRepository.GetByIdAsync(id);
        if (package == null)
        {
            return false;
        }

        // Check if package has active customer packages
        var hasActiveCustomerPackages = await _packageRepository.HasActiveCustomerPackagesAsync(id);
        if (hasActiveCustomerPackages)
        {
            throw new InvalidOperationException("Aktif müşteri paketleri olan eğitim paketi silinemez.");
        }

        await _packageRepository.DeleteAsync(package);
        await _context.SaveChangesAsync();

        // Invalidate cache after deleting a package
        _cacheService.Remove(ActivePackagesCacheKey);

        return true;
    }

    public async Task<CustomerPackageDto> AssignPackageToCustomerAsync(AssignPackageToCustomerDto dto)
    {
        var tenantId = _tenantService.GetCurrentTenantId();

        // Validate customer exists
        var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);
        if (customer == null)
        {
            throw new KeyNotFoundException($"Müşteri bulunamadı: {dto.CustomerId}");
        }

        // Validate package exists
        var package = await _packageRepository.GetByIdAsync(dto.EducationPackageId);
        if (package == null)
        {
            throw new KeyNotFoundException($"Eğitim paketi bulunamadı: {dto.EducationPackageId}");
        }

        if (!package.IsActive)
        {
            throw new InvalidOperationException("Pasif eğitim paketi atanamaz.");
        }

        // Enforce single active package rule (Requirement 8.2)
        var existingActivePackage = await _customerRepository.GetActivePackageAsync(dto.CustomerId);
        if (existingActivePackage != null)
        {
            // Deactivate the existing package
            existingActivePackage.IsActive = false;
            await _context.SaveChangesAsync();
        }

        // Create new customer package
        var endDate = dto.StartDate.AddDays(package.DurationDays);
        var customerPackage = new CustomerPackage
        {
            TenantId = tenantId,
            CustomerId = dto.CustomerId,
            EducationPackageId = dto.EducationPackageId,
            StartDate = dto.StartDate,
            EndDate = endDate,
            IsActive = true
        };

        _context.CustomerPackages.Add(customerPackage);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        var created = await _context.CustomerPackages
            .Include(cp => cp.EducationPackage)
            .FirstOrDefaultAsync(cp => cp.Id == customerPackage.Id);

        return MapToCustomerPackageDto(created!);
    }

    public async Task<CustomerPackageDto?> GetActiveCustomerPackageAsync(int customerId)
    {
        var customerPackage = await _context.CustomerPackages
            .Include(cp => cp.EducationPackage)
            .FirstOrDefaultAsync(cp => cp.CustomerId == customerId && 
                                      cp.IsActive && 
                                      cp.EndDate >= DateTime.UtcNow);
        
        return customerPackage != null ? MapToCustomerPackageDto(customerPackage) : null;
    }

    public async Task<List<CustomerPackageDto>> GetCustomerPackageHistoryAsync(int customerId)
    {
        var packages = await _context.CustomerPackages
            .Include(cp => cp.EducationPackage)
            .Where(cp => cp.CustomerId == customerId)
            .OrderByDescending(cp => cp.StartDate)
            .ToListAsync();

        return packages.Select(MapToCustomerPackageDto).ToList();
    }

    public async Task<bool> DeactivateCustomerPackageAsync(int customerPackageId)
    {
        var customerPackage = await _context.CustomerPackages.FindAsync(customerPackageId);
        if (customerPackage == null)
        {
            return false;
        }

        customerPackage.IsActive = false;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ActivateCustomerPackageAsync(int customerPackageId)
    {
        var customerPackage = await _context.CustomerPackages.FindAsync(customerPackageId);
        if (customerPackage == null)
        {
            return false;
        }

        customerPackage.IsActive = true;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteCustomerPackageAsync(int customerPackageId)
    {
        var customerPackage = await _context.CustomerPackages.FindAsync(customerPackageId);
        if (customerPackage == null)
        {
            return false;
        }

        // Sadece pasif paketler silinebilir
        if (customerPackage.IsActive)
        {
            throw new InvalidOperationException("Aktif paketler silinemez. Önce paketi deaktif edin.");
        }

        _context.CustomerPackages.Remove(customerPackage);
        await _context.SaveChangesAsync();

        return true;
    }

    private static EducationPackageDto MapToDto(EducationPackage package)
    {
        return new EducationPackageDto
        {
            Id = package.Id,
            TenantId = package.TenantId,
            Name = package.Name,
            WeeklyLessonCount = package.WeeklyLessonCount,
            HourlyRate = package.HourlyRate,
            DurationDays = package.DurationDays,
            IsActive = package.IsActive
        };
    }

    private static CustomerPackageDto MapToCustomerPackageDto(CustomerPackage customerPackage)
    {
        return new CustomerPackageDto
        {
            Id = customerPackage.Id,
            TenantId = customerPackage.TenantId,
            CustomerId = customerPackage.CustomerId,
            EducationPackageId = customerPackage.EducationPackageId,
            PackageName = customerPackage.EducationPackage?.Name ?? string.Empty,
            WeeklyLessonCount = customerPackage.EducationPackage?.WeeklyLessonCount ?? 0,
            StartDate = customerPackage.StartDate,
            EndDate = customerPackage.EndDate,
            IsActive = customerPackage.IsActive
        };
    }
}
