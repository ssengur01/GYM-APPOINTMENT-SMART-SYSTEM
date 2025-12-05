using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class TenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public TenantService(
        IHttpContextAccessor httpContextAccessor,
        ApplicationDbContext context,
        ICacheService cacheService)
    {
        _httpContextAccessor = httpContextAccessor;
        _context = context;
        _cacheService = cacheService;
    }

    public int GetCurrentTenantId()
    {
        var tenantIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("TenantId")?.Value;
        if (int.TryParse(tenantIdClaim, out var tenantId))
        {
            return tenantId;
        }
        return 0;
    }

    public void SetCurrentTenantId(int tenantId)
    {
        // Not needed with HttpContext approach
    }

    /// <summary>
    /// Gets the current tenant with caching for performance
    /// Cache expires after 1 hour
    /// </summary>
    public async Task<Tenant?> GetCurrentTenantAsync()
    {
        var tenantId = GetCurrentTenantId();
        if (tenantId == 0)
        {
            return null;
        }

        var cacheKey = $"Tenant_{tenantId}";
        
        return await _cacheService.GetOrSetAsync(
            cacheKey,
            async () => await _context.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == tenantId),
            TimeSpan.FromHours(1)
        );
    }
}
