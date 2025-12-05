using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface IHolidayRepository : IRepository<Holiday>
{
    Task<IEnumerable<Holiday>> GetHolidaysInRangeAsync(DateTime startDate, DateTime endDate);
    Task<bool> IsHolidayAsync(DateTime date);
    Task<List<Holiday>> GetHolidaysForMonthAsync(int tenantId, int year, int month);
    Task<Holiday?> GetByDateAsync(DateTime date, int tenantId);
}
