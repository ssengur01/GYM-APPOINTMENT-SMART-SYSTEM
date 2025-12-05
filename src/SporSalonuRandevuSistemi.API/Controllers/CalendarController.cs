using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "StudioAdmin,Trainer")]
public class CalendarController : BaseController
{
    private readonly ICalendarService _calendarService;

    public CalendarController(ICalendarService calendarService)
    {
        _calendarService = calendarService;
    }

    [HttpGet("daily")]
    public async Task<IActionResult> GetDailyView([FromQuery] DateTime? date = null)
    {
        try
        {
            var targetDate = date ?? DateTime.Today;
            var calendarView = await _calendarService.GetDailyViewAsync(targetDate);
            return Ok(calendarView);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Günlük takvim görünümü getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("weekly")]
    public async Task<IActionResult> GetWeeklyView([FromQuery] DateTime? weekStartDate = null)
    {
        try
        {
            // If no date provided, use the start of the current week (Monday)
            var targetDate = weekStartDate ?? GetStartOfWeek(DateTime.Today);
            var calendarView = await _calendarService.GetWeeklyViewAsync(targetDate);
            return Ok(calendarView);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Haftalık takvim görünümü getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("monthly")]
    public async Task<IActionResult> GetMonthlyView([FromQuery] int? year = null, [FromQuery] int? month = null)
    {
        try
        {
            var targetYear = year ?? DateTime.Today.Year;
            var targetMonth = month ?? DateTime.Today.Month;

            if (targetYear < 2000 || targetYear > 2100)
            {
                return BadRequest(new { message = "Geçerli bir yıl giriniz (2000-2100)" });
            }

            if (targetMonth < 1 || targetMonth > 12)
            {
                return BadRequest(new { message = "Geçerli bir ay giriniz (1-12)" });
            }

            var calendarView = await _calendarService.GetMonthlyViewAsync(targetYear, targetMonth);
            return Ok(calendarView);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Aylık takvim görünümü getirme başarısız: {ex.Message}" });
        }
    }

    private DateTime GetStartOfWeek(DateTime date)
    {
        // Get Monday of the current week
        var diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.AddDays(-1 * diff).Date;
    }
}
