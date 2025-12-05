using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class AuthorizationService : IAuthorizationService
{
    private readonly ApplicationDbContext _context;

    public AuthorizationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CanAccessResourceAsync(int userId, string resource, string action)
    {
        var user = await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

        if (user == null)
            return false;

        // SuperAdmin can only access tenant management and platform-level settings
        if (user.Role == UserRole.SuperAdmin)
        {
            return resource.StartsWith("tenant", StringComparison.OrdinalIgnoreCase) ||
                   resource.StartsWith("platform", StringComparison.OrdinalIgnoreCase);
        }

        // StudioAdmin can access all resources within their tenant
        if (user.Role == UserRole.StudioAdmin)
        {
            return true;
        }

        // Trainer can only access their own appointments and shifts
        if (user.Role == UserRole.Trainer)
        {
            return resource.StartsWith("appointment", StringComparison.OrdinalIgnoreCase) ||
                   resource.StartsWith("shift", StringComparison.OrdinalIgnoreCase);
        }

        // Customer can only access their own appointments and packages
        if (user.Role == UserRole.Customer)
        {
            return resource.StartsWith("appointment", StringComparison.OrdinalIgnoreCase) ||
                   resource.StartsWith("package", StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    public async Task<bool> IsInRoleAsync(int userId, UserRole role)
    {
        var user = await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

        return user?.Role == role;
    }

    public async Task<bool> CanAccessTenantDataAsync(int userId, int tenantId)
    {
        var user = await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

        if (user == null)
            return false;

        // SuperAdmin cannot access tenant-specific data
        if (user.Role == UserRole.SuperAdmin)
            return false;

        // All other roles can only access their own tenant's data
        return user.TenantId == tenantId;
    }

    public async Task<bool> CanAccessTrainerDataAsync(int userId, int trainerId)
    {
        var user = await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

        if (user == null)
            return false;

        // SuperAdmin cannot access trainer data
        if (user.Role == UserRole.SuperAdmin)
            return false;

        // StudioAdmin can access all trainers in their tenant
        if (user.Role == UserRole.StudioAdmin)
        {
            var trainer = await _context.Set<Domain.Entities.Trainer>()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == trainerId);

            return trainer != null && trainer.TenantId == user.TenantId;
        }

        // Trainer can only access their own data
        if (user.Role == UserRole.Trainer)
        {
            var trainer = await _context.Set<Domain.Entities.Trainer>()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == trainerId && t.UserId == userId);

            return trainer != null;
        }

        return false;
    }

    public async Task<bool> CanAccessCustomerDataAsync(int userId, int customerId)
    {
        var user = await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

        if (user == null)
            return false;

        // SuperAdmin cannot access customer data
        if (user.Role == UserRole.SuperAdmin)
            return false;

        // StudioAdmin can access all customers in their tenant
        if (user.Role == UserRole.StudioAdmin)
        {
            var customer = await _context.Set<Domain.Entities.Customer>()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == customerId);

            return customer != null && customer.TenantId == user.TenantId;
        }

        // Customer can only access their own data
        if (user.Role == UserRole.Customer)
        {
            var customer = await _context.Set<Domain.Entities.Customer>()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == customerId && c.UserId == userId);

            return customer != null;
        }

        return false;
    }
}
