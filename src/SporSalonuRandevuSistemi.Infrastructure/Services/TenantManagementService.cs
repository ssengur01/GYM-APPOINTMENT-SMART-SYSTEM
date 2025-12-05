using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class TenantManagementService : ITenantManagementService
{
    private readonly ApplicationDbContext _context;
    private readonly ITenantRepository _tenantRepository;

    public TenantManagementService(
        ApplicationDbContext context,
        ITenantRepository tenantRepository)
    {
        _context = context;
        _tenantRepository = tenantRepository;
    }

    public async Task<TenantDto> CreateTenantAsync(CreateTenantDto dto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Tenant adı gereklidir", nameof(dto.Name));

        if (string.IsNullOrWhiteSpace(dto.ContactEmail))
            throw new ArgumentException("İletişim e-postası gereklidir", nameof(dto.ContactEmail));

        if (string.IsNullOrWhiteSpace(dto.AdminEmail))
            throw new ArgumentException("Admin e-postası gereklidir", nameof(dto.AdminEmail));

        if (string.IsNullOrWhiteSpace(dto.AdminPassword))
            throw new ArgumentException("Admin şifresi gereklidir", nameof(dto.AdminPassword));

        // Check if email already exists
        var existingUser = await _context.Users
            .IgnoreQueryFilters()
            .AnyAsync(u => u.Email == dto.AdminEmail);

        if (existingUser)
            throw new InvalidOperationException("Bu e-posta adresi zaten kullanılıyor");

        // Use execution strategy to handle transactions with retry logic
        var strategy = _context.Database.CreateExecutionStrategy();
        
        return await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Create tenant
                var tenant = new Tenant
                {
                    Name = dto.Name,
                    ContactEmail = dto.ContactEmail,
                    TaxNumber = dto.TaxNumber,
                    TaxAddress = dto.TaxAddress,
                    PhoneNumber = dto.PhoneNumber,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                await _tenantRepository.AddAsync(tenant);
                await _context.SaveChangesAsync();

                // Create admin user for the tenant
                var adminUser = new User
                {
                    TenantId = tenant.Id,
                    Email = dto.AdminEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.AdminPassword, workFactor: 10),
                    Role = UserRole.StudioAdmin,
                    IsActive = true
                };

                _context.Users.Add(adminUser);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new TenantDto
                {
                    Id = tenant.Id,
                    Name = tenant.Name,
                    ContactEmail = tenant.ContactEmail,
                    TaxNumber = tenant.TaxNumber,
                    TaxAddress = tenant.TaxAddress,
                    PhoneNumber = tenant.PhoneNumber,
                    IsActive = tenant.IsActive,
                    CreatedAt = tenant.CreatedAt,
                    AdminUserId = adminUser.Id
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        });
    }

    public async Task<TenantDto> UpdateTenantAsync(UpdateTenantDto dto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Tenant adı gereklidir", nameof(dto.Name));

        if (string.IsNullOrWhiteSpace(dto.ContactEmail))
            throw new ArgumentException("İletişim e-postası gereklidir", nameof(dto.ContactEmail));

        var tenant = await _context.Tenants
            .IgnoreQueryFilters()
            .Include(t => t.Users)
            .FirstOrDefaultAsync(t => t.Id == dto.Id);

        if (tenant == null)
            throw new KeyNotFoundException($"Tenant bulunamadı: {dto.Id}");

        // Update tenant properties
        tenant.Name = dto.Name;
        tenant.ContactEmail = dto.ContactEmail;
        tenant.TaxNumber = dto.TaxNumber;
        tenant.TaxAddress = dto.TaxAddress;
        tenant.PhoneNumber = dto.PhoneNumber;

        await _context.SaveChangesAsync();

        var adminUser = tenant.Users.FirstOrDefault(u => u.Role == UserRole.StudioAdmin);

        return new TenantDto
        {
            Id = tenant.Id,
            Name = tenant.Name,
            ContactEmail = tenant.ContactEmail,
            TaxNumber = tenant.TaxNumber,
            TaxAddress = tenant.TaxAddress,
            PhoneNumber = tenant.PhoneNumber,
            IsActive = tenant.IsActive,
            CreatedAt = tenant.CreatedAt,
            AdminUserId = adminUser?.Id ?? 0
        };
    }

    public async Task<TenantDto> GetTenantByIdAsync(int tenantId)
    {
        var tenant = await _context.Tenants
            .IgnoreQueryFilters()
            .Include(t => t.Users)
            .FirstOrDefaultAsync(t => t.Id == tenantId);

        if (tenant == null)
            throw new KeyNotFoundException($"Tenant bulunamadı: {tenantId}");

        var adminUser = tenant.Users.FirstOrDefault(u => u.Role == UserRole.StudioAdmin);

        return new TenantDto
        {
            Id = tenant.Id,
            Name = tenant.Name,
            ContactEmail = tenant.ContactEmail,
            TaxNumber = tenant.TaxNumber,
            TaxAddress = tenant.TaxAddress,
            PhoneNumber = tenant.PhoneNumber,
            IsActive = tenant.IsActive,
            CreatedAt = tenant.CreatedAt,
            AdminUserId = adminUser?.Id ?? 0
        };
    }

    public async Task<List<TenantDto>> GetAllTenantsAsync()
    {
        var tenants = await _context.Tenants
            .IgnoreQueryFilters()
            .Include(t => t.Users)
            .ToListAsync();

        return tenants.Select(t =>
        {
            var adminUser = t.Users.FirstOrDefault(u => u.Role == UserRole.StudioAdmin);
            return new TenantDto
            {
                Id = t.Id,
                Name = t.Name,
                ContactEmail = t.ContactEmail,
                TaxNumber = t.TaxNumber,
                TaxAddress = t.TaxAddress,
                PhoneNumber = t.PhoneNumber,
                IsActive = t.IsActive,
                CreatedAt = t.CreatedAt,
                AdminUserId = adminUser?.Id ?? 0
            };
        }).ToList();
    }

    public async Task<bool> ActivateTenantAsync(int tenantId)
    {
        var tenant = await _context.Tenants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == tenantId);

        if (tenant == null)
            throw new KeyNotFoundException($"Tenant bulunamadı: {tenantId}");

        if (tenant.IsActive)
            return false; // Already active

        tenant.IsActive = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeactivateTenantAsync(int tenantId)
    {
        var tenant = await _context.Tenants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == tenantId);

        if (tenant == null)
            throw new KeyNotFoundException($"Tenant bulunamadı: {tenantId}");

        if (!tenant.IsActive)
            return false; // Already inactive

        tenant.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<User> AssignAdminAsync(AssignAdminDto dto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new ArgumentException("E-posta gereklidir", nameof(dto.Email));

        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new ArgumentException("Şifre gereklidir", nameof(dto.Password));

        // Check if tenant exists and is active
        var tenant = await _context.Tenants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == dto.TenantId);

        if (tenant == null)
            throw new KeyNotFoundException($"Tenant bulunamadı: {dto.TenantId}");

        if (!tenant.IsActive)
            throw new InvalidOperationException("Tenant aktif değil");

        // Check if email already exists
        var existingUser = await _context.Users
            .IgnoreQueryFilters()
            .AnyAsync(u => u.Email == dto.Email);

        if (existingUser)
            throw new InvalidOperationException("Bu e-posta adresi zaten kullanılıyor");

        // Create admin user
        var adminUser = new User
        {
            TenantId = dto.TenantId,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 10),
            Role = UserRole.StudioAdmin,
            IsActive = true
        };

        _context.Users.Add(adminUser);
        await _context.SaveChangesAsync();

        return adminUser;
    }

    public async Task<AdminCredentialsDto?> GetAdminCredentialsAsync(int tenantId)
    {
        // Check if tenant exists
        var tenant = await _context.Tenants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == tenantId);

        if (tenant == null)
            return null;

        // Query admin user directly
        var adminUser = await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.TenantId == tenantId && u.Role == UserRole.StudioAdmin);

        if (adminUser == null)
            return null;

        // NOT: Gerçek uygulamalarda şifre hash'ini çözmek güvenlik riski oluşturur.
        // Bu özellik sadece demo/test amaçlıdır.
        // Üretim ortamında şifre sıfırlama mekanizması kullanılmalıdır.
        return new AdminCredentialsDto
        {
            Email = adminUser.Email,
            Password = "***Şifreler hash'lenmiş olarak saklanır***",
            FirstName = "Admin",
            LastName = tenant.Name
        };
    }

    public async Task<bool> IsTenantActiveAsync(int tenantId)
    {
        return await _tenantRepository.IsActiveAsync(tenantId);
    }
}
