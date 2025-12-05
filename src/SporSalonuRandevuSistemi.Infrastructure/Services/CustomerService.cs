using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly ApplicationDbContext _context;
    private readonly ICustomerRepository _customerRepository;
    private readonly ITenantService _tenantService;

    public CustomerService(
        ApplicationDbContext context,
        ICustomerRepository customerRepository,
        ITenantService tenantService)
    {
        _context = context;
        _customerRepository = customerRepository;
        _tenantService = tenantService;
    }

    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto dto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(dto.FirstName))
            throw new ArgumentException("Müşteri adı gereklidir", nameof(dto.FirstName));

        if (string.IsNullOrWhiteSpace(dto.LastName))
            throw new ArgumentException("Müşteri soyadı gereklidir", nameof(dto.LastName));

        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new ArgumentException("E-posta gereklidir", nameof(dto.Email));

        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            User? user = null;

            // Create user if password is provided (customer wants login access)
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                // Check if email already exists
                var existingUser = await _context.Users
                    .AnyAsync(u => u.Email == dto.Email);

                if (existingUser)
                    throw new InvalidOperationException("Bu e-posta adresi zaten kullanılıyor");

                user = new User
                {
                    TenantId = tenantId,
                    Email = dto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 10),
                    Role = UserRole.Customer,
                    IsActive = true
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }

            // Create customer
            var customer = new Customer
            {
                TenantId = tenantId,
                UserId = user?.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber ?? string.Empty,
                Email = dto.Email,
                Level = dto.Level,
                IsActive = true
            };

            await _customerRepository.AddAsync(customer);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return new CustomerDto
            {
                Id = customer.Id,
                TenantId = customer.TenantId,
                UserId = customer.UserId,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                Level = customer.Level,
                IsActive = customer.IsActive,
                HasActivePackage = false
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<CustomerDto> GetCustomerByIdAsync(int id)
    {
        var customer = await _customerRepository.GetByIdWithPackagesAsync(id);

        if (customer == null)
            throw new KeyNotFoundException($"Müşteri bulunamadı: {id}");

        var hasActivePackage = customer.Packages?.Any(p => p.IsActive && p.EndDate >= DateTime.UtcNow) ?? false;

        return new CustomerDto
        {
            Id = customer.Id,
            TenantId = customer.TenantId,
            UserId = customer.UserId,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            PhoneNumber = customer.PhoneNumber,
            Email = customer.Email,
            Level = customer.Level,
            IsActive = customer.IsActive,
            HasActivePackage = hasActivePackage
        };
    }

    public async Task<CustomerDto?> GetCustomerByUserIdAsync(int userId)
    {
        var customerDto = await _context.Customers
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                TenantId = c.TenantId,
                UserId = c.UserId,
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                Level = c.Level,
                IsActive = c.IsActive,
                HasActivePackage = _context.CustomerPackages
                    .Any(p => p.CustomerId == c.Id && p.IsActive && p.EndDate >= DateTime.UtcNow)
            })
            .FirstOrDefaultAsync();

        return customerDto;
    }

    public async Task<List<CustomerDto>> GetAllCustomersAsync()
    {
        var customers = await _context.Customers
            .AsNoTracking()
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                TenantId = c.TenantId,
                UserId = c.UserId,
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                Level = c.Level,
                IsActive = c.IsActive,
                HasActivePackage = _context.CustomerPackages
                    .Any(p => p.CustomerId == c.Id && p.IsActive && p.EndDate >= DateTime.UtcNow)
            })
            .ToListAsync();

        return customers;
    }

    public async Task<List<CustomerDto>> GetActiveCustomersAsync()
    {
        var customers = await _customerRepository.GetActiveCustomersAsync();

        return customers.Select(c => new CustomerDto
        {
            Id = c.Id,
            TenantId = c.TenantId,
            UserId = c.UserId,
            FirstName = c.FirstName,
            LastName = c.LastName,
            PhoneNumber = c.PhoneNumber,
            Email = c.Email,
            Level = c.Level,
            IsActive = c.IsActive,
            HasActivePackage = false // Will need to load separately if needed
        }).ToList();
    }

    public async Task<CustomerDto> UpdateCustomerAsync(UpdateCustomerDto dto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(dto.FirstName))
            throw new ArgumentException("Müşteri adı gereklidir", nameof(dto.FirstName));

        if (string.IsNullOrWhiteSpace(dto.LastName))
            throw new ArgumentException("Müşteri soyadı gereklidir", nameof(dto.LastName));

        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new ArgumentException("E-posta gereklidir", nameof(dto.Email));

        var customer = await _customerRepository.GetByIdWithPackagesAsync(dto.Id);

        if (customer == null)
            throw new KeyNotFoundException($"Müşteri bulunamadı: {dto.Id}");

        // Update customer information including seviye
        customer.FirstName = dto.FirstName;
        customer.LastName = dto.LastName;
        customer.PhoneNumber = dto.PhoneNumber ?? string.Empty;
        customer.Email = dto.Email;
        customer.Level = dto.Level;
        customer.IsActive = dto.IsActive;

        // Update password if provided
        if (!string.IsNullOrWhiteSpace(dto.Password) && customer.UserId.HasValue)
        {
            var user = await _context.Users.FindAsync(customer.UserId.Value);
            if (user != null)
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 10);
                _context.Users.Update(user);
            }
        }

        await _customerRepository.UpdateAsync(customer);
        await _context.SaveChangesAsync();

        var hasActivePackage = customer.Packages?.Any(p => p.IsActive && p.EndDate >= DateTime.UtcNow) ?? false;

        return new CustomerDto
        {
            Id = customer.Id,
            TenantId = customer.TenantId,
            UserId = customer.UserId,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            PhoneNumber = customer.PhoneNumber,
            Email = customer.Email,
            Level = customer.Level,
            IsActive = customer.IsActive,
            HasActivePackage = hasActivePackage
        };
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);

        if (customer == null)
            throw new KeyNotFoundException($"Müşteri bulunamadı: {id}");

        // Check for active appointments (referential integrity)
        var hasActiveAppointments = await _customerRepository.HasActiveAppointmentsAsync(id);

        if (hasActiveAppointments)
            throw new InvalidOperationException("Aktif randevuları olan müşteri silinemez");

        // Hard delete - remove from database
        // IMPORTANT: Delete customer FIRST, then user (because of foreign key constraint)
        var userId = customer.UserId;
        
        // First delete customer
        await _customerRepository.DeleteAsync(customer);
        await _context.SaveChangesAsync();

        // Then delete associated user if exists
        if (userId.HasValue)
        {
            var user = await _context.Users.FindAsync(userId.Value);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        return true;
    }

    public async Task<bool> HasActivePackageAsync(int customerId)
    {
        return await _context.CustomerPackages
            .AsNoTracking()
            .AnyAsync(cp => cp.CustomerId == customerId && 
                           cp.IsActive &&
                           cp.EndDate >= DateTime.UtcNow);
    }

    public async Task<List<ExpiringPackageDto>> GetExpiringPackagesAsync(int daysThreshold = 7)
    {
        var today = DateTime.UtcNow.Date;
        var thresholdDate = today.AddDays(daysThreshold);

        var expiringPackages = await _context.CustomerPackages
            .AsNoTracking()
            .Include(cp => cp.Customer)
            .Include(cp => cp.EducationPackage)
            .Where(cp => cp.IsActive && 
                        cp.EndDate.Date >= today && 
                        cp.EndDate.Date <= thresholdDate)
            .OrderBy(cp => cp.EndDate)
            .ToListAsync();

        var result = new List<ExpiringPackageDto>();

        foreach (var package in expiringPackages)
        {
            // Paket süresince yapılan toplam randevu sayısını hesapla
            var totalAppointments = await _context.Appointments
                .AsNoTracking()
                .CountAsync(a => a.CustomerId == package.CustomerId &&
                               a.DateTime >= package.StartDate &&
                               a.DateTime <= package.EndDate &&
                               a.Status != Domain.Enums.AppointmentStatus.Cancelled);

            // Toplam ders sayısını hesapla (haftalık ders * süre / 7)
            var totalWeeks = package.EducationPackage.DurationDays / 7;
            var totalLessons = package.EducationPackage.WeeklyLessonCount * totalWeeks;
            var remainingLessons = totalLessons - totalAppointments;
            var daysRemaining = (package.EndDate.Date - today).Days;

            result.Add(new ExpiringPackageDto
            {
                CustomerPackageId = package.Id,
                CustomerId = package.CustomerId,
                CustomerName = $"{package.Customer.FirstName} {package.Customer.LastName}",
                PhoneNumber = package.Customer.PhoneNumber ?? string.Empty,
                PackageId = package.EducationPackageId,
                PackageName = package.EducationPackage.Name,
                StartDate = package.StartDate,
                EndDate = package.EndDate,
                DaysRemaining = daysRemaining,
                RemainingLessons = remainingLessons > 0 ? remainingLessons : 0,
                TotalLessons = totalLessons
            });
        }

        return result;
    }

    public async Task<bool> ConfirmPackageExpirationAsync(int customerPackageId)
    {
        var package = await _context.CustomerPackages
            .FirstOrDefaultAsync(cp => cp.Id == customerPackageId);

        if (package == null)
        {
            return false;
        }

        // Paketi pasif hale getir (veritabanında kalır ama artık aktif değil)
        package.IsActive = false;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<ExtendPackageResultDto?> ExtendPackageAsync(int customerPackageId, int educationPackageId)
    {
        var package = await _context.CustomerPackages
            .FirstOrDefaultAsync(cp => cp.Id == customerPackageId);

        if (package == null)
        {
            return null;
        }

        // Seçilen eğitim paketini al
        var educationPackage = await _context.EducationPackages
            .AsNoTracking()
            .FirstOrDefaultAsync(ep => ep.Id == educationPackageId);

        if (educationPackage == null)
        {
            return null;
        }

        // Bitiş tarihini paketin süresi kadar uzat
        var extensionDays = educationPackage.DurationDays;
        package.EndDate = package.EndDate.AddDays(extensionDays);
        await _context.SaveChangesAsync();

        return new ExtendPackageResultDto
        {
            NewEndDate = package.EndDate,
            ExtensionDays = extensionDays,
            PackageName = educationPackage.Name
        };
    }
}
