using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "StudioAdmin")]
public class HolidayController : BaseController
{
    private readonly IHolidayService _holidayService;

    public HolidayController(IHolidayService holidayService)
    {
        _holidayService = holidayService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateHoliday([FromBody] CreateHolidayDto dto)
    {
        try
        {
            if (dto.Date == default)
            {
                return BadRequest(new { message = "Geçerli bir tarih giriniz" });
            }

            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                return BadRequest(new { message = "Açıklama gereklidir" });
            }

            var holiday = await _holidayService.CreateHolidayAsync(dto);
            return CreatedAtAction(nameof(GetHoliday), new { id = holiday.Id }, holiday);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Tatil günü oluşturma başarısız: {ex.Message}" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetHoliday(int id)
    {
        try
        {
            var holiday = await _holidayService.GetHolidayByIdAsync(id);
            if (holiday == null)
            {
                return NotFound(new { message = "Tatil günü bulunamadı" });
            }

            return Ok(holiday);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Tatil günü getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAllHolidays([FromQuery] int? year = null)
    {
        try
        {
            var holidays = await _holidayService.GetAllHolidaysAsync();

            // Filter by year if specified
            if (year.HasValue)
            {
                holidays = holidays.Where(h => h.Date.Year == year.Value).ToList();
            }

            return Ok(holidays);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Tatil günleri getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("range")]
    public async Task<IActionResult> GetHolidaysInRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        try
        {
            if (startDate == default || endDate == default)
            {
                return BadRequest(new { message = "Başlangıç ve bitiş tarihleri gereklidir" });
            }

            if (startDate > endDate)
            {
                return BadRequest(new { message = "Başlangıç tarihi bitiş tarihinden önce olmalıdır" });
            }

            var holidays = await _holidayService.GetHolidaysInRangeAsync(startDate, endDate);
            return Ok(holidays);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Tatil günleri getirme başarısız: {ex.Message}" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHoliday(int id, [FromBody] UpdateHolidayDto dto)
    {
        try
        {
            if (dto.Date == default)
            {
                return BadRequest(new { message = "Geçerli bir tarih giriniz" });
            }

            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                return BadRequest(new { message = "Açıklama gereklidir" });
            }

            var holiday = await _holidayService.UpdateHolidayAsync(id, dto);
            if (holiday == null)
            {
                return NotFound(new { message = "Tatil günü bulunamadı" });
            }

            return Ok(holiday);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Tatil günü güncelleme başarısız: {ex.Message}" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHoliday(int id)
    {
        try
        {
            var result = await _holidayService.DeleteHolidayAsync(id);
            if (!result)
            {
                return NotFound(new { message = "Tatil günü bulunamadı" });
            }

            return Ok(new { message = "Tatil günü başarıyla silindi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Tatil günü silme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("check/{date}")]
    public async Task<IActionResult> IsHoliday(DateTime date)
    {
        try
        {
            if (date == default)
            {
                return BadRequest(new { message = "Geçerli bir tarih giriniz" });
            }

            var isHoliday = await _holidayService.IsHolidayAsync(date);
            return Ok(new { date = date, isHoliday = isHoliday });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Tatil günü kontrolü başarısız: {ex.Message}" });
        }
    }
}
