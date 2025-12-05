using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class EmailSettingsRepository : IEmailSettingsRepository
{
    private readonly ApplicationDbContext _context;

    public EmailSettingsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TenantEmailSettings?> GetByTenantIdAsync(int tenantId)
    {
        return await _context.TenantEmailSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.TenantId == tenantId);
    }

    public async Task<TenantEmailSettings> CreateAsync(TenantEmailSettings settings)
    {
        await _context.TenantEmailSettings.AddAsync(settings);
        await _context.SaveChangesAsync();
        return settings;
    }

    public async Task<TenantEmailSettings> UpdateAsync(TenantEmailSettings settings)
    {
        _context.TenantEmailSettings.Update(settings);
        await _context.SaveChangesAsync();
        return settings;
    }

    public async Task<bool> DeleteAsync(int tenantId)
    {
        var settings = await _context.TenantEmailSettings
            .FirstOrDefaultAsync(s => s.TenantId == tenantId);
        
        if (settings == null)
            return false;

        _context.TenantEmailSettings.Remove(settings);
        await _context.SaveChangesAsync();
        return true;
    }
}
