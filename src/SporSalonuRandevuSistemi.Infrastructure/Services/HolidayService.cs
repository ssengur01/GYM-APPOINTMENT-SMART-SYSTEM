using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class HolidayService : IHolidayService
{
    private readonly IHolidayRepository _holidayRepository;
    private readonly ITenantService _tenantService;

    public HolidayService(IHolidayRepository holidayRepository, ITenantService tenantService)
    {
        _holidayRepository = holidayRepository;
        _tenantService = tenantService;
    }

    public async Task<HolidayDto> CreateHolidayAsync(CreateHolidayDto dto)
    {
        var tenantId = _tenantService.GetCurrentTenantId();

        // Check for duplicate holiday on the same date
        var existing = await _holidayRepository.GetByDateAsync(dto.Date.Date, tenantId);
        if (existing != null)
        {
            throw new InvalidOperationException("Bu tarihte zaten bir tatil günü tanımlı");
        }

        var holiday = new Holiday
        {
            TenantId = tenantId,
            Date = dto.Date.Date, // Ensure only date part is stored
            Description = dto.Description,
            IsOfficial = dto.IsOfficial
        };

        var created = await _holidayRepository.AddAsync(holiday);

        return MapToDto(created);
    }

    public async Task<HolidayDto?> GetHolidayByIdAsync(int id)
    {
        var holiday = await _holidayRepository.GetByIdAsync(id);
        return holiday != null ? MapToDto(holiday) : null;
    }

    public async Task<IEnumerable<HolidayDto>> GetAllHolidaysAsync()
    {
        var holidays = await _holidayRepository.GetAllAsync();
        return holidays.Select(MapToDto);
    }

    public async Task<IEnumerable<HolidayDto>> GetHolidaysInRangeAsync(DateTime startDate, DateTime endDate)
    {
        var holidays = await _holidayRepository.GetHolidaysInRangeAsync(startDate, endDate);
        return holidays.Select(MapToDto);
    }

    public async Task<HolidayDto> UpdateHolidayAsync(int id, UpdateHolidayDto dto)
    {
        var holiday = await _holidayRepository.GetByIdAsync(id);
        if (holiday == null)
        {
            throw new KeyNotFoundException($"Tatil günü bulunamadı: {id}");
        }

        // Check for duplicate holiday on the new date (if date is being changed)
        if (holiday.Date.Date != dto.Date.Date)
        {
            var tenantId = _tenantService.GetCurrentTenantId();
            var existing = await _holidayRepository.GetByDateAsync(dto.Date.Date, tenantId);
            if (existing != null && existing.Id != id)
            {
                throw new InvalidOperationException("Bu tarihte zaten bir tatil günü tanımlı");
            }
        }

        holiday.Date = dto.Date.Date;
        holiday.Description = dto.Description;
        holiday.IsOfficial = dto.IsOfficial;

        await _holidayRepository.UpdateAsync(holiday);

        return MapToDto(holiday);
    }

    public async Task<bool> DeleteHolidayAsync(int id)
    {
        var holiday = await _holidayRepository.GetByIdAsync(id);
        if (holiday == null)
        {
            return false;
        }

        await _holidayRepository.DeleteAsync(holiday);
        return true;
    }

    public async Task<bool> IsHolidayAsync(DateTime date)
    {
        return await _holidayRepository.IsHolidayAsync(date);
    }

    private static HolidayDto MapToDto(Holiday entity)
    {
        return new HolidayDto
        {
            Id = entity.Id,
            TenantId = entity.TenantId,
            Date = entity.Date,
            Description = entity.Description,
            IsOfficial = entity.IsOfficial
        };
    }
}
