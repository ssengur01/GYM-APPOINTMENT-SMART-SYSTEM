using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class HolidayRepository : Repository<Holiday>, IHolidayRepository
{
    public HolidayRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Holiday>> GetHolidaysInRangeAsync(DateTime startDate, DateTime endDate)
    {
        // Tenant filtering is handled by global query filter in ApplicationDbContext
        return await _context.Holidays
            .AsNoTracking()
            .Where(h => h.Date >= startDate.Date && h.Date <= endDate.Date)
            .OrderBy(h => h.Date)
            .ToListAsync();
    }

    public async Task<bool> IsHolidayAsync(DateTime date)
    {
        return await _context.Holidays
            .AsNoTracking()
            .AnyAsync(h => h.Date.Date == date.Date);
    }

    public async Task<List<Holiday>> GetHolidaysForMonthAsync(int tenantId, int year, int month)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        return await _context.Holidays
            .AsNoTracking()
            .Where(h => h.TenantId == tenantId &&
                       h.Date >= startDate &&
                       h.Date <= endDate)
            .OrderBy(h => h.Date)
            .ToListAsync();
    }

    public async Task<Holiday?> GetByDateAsync(DateTime date, int tenantId)
    {
        return await _context.Holidays
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Date.Date == date.Date && h.TenantId == tenantId);
    }
}
