using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IHolidayService
{
    Task<HolidayDto> CreateHolidayAsync(CreateHolidayDto dto);
    Task<HolidayDto?> GetHolidayByIdAsync(int id);
    Task<IEnumerable<HolidayDto>> GetAllHolidaysAsync();
    Task<IEnumerable<HolidayDto>> GetHolidaysInRangeAsync(DateTime startDate, DateTime endDate);
    Task<HolidayDto> UpdateHolidayAsync(int id, UpdateHolidayDto dto);
    Task<bool> DeleteHolidayAsync(int id);
    Task<bool> IsHolidayAsync(DateTime date);
}
