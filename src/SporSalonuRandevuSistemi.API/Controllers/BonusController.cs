using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "StudioAdmin")]
public class BonusController : BaseController
{
    private readonly IBonusRuleService _bonusRuleService;
    private readonly IPrimReportingService _primReportingService;

    public BonusController(
        IBonusRuleService bonusRuleService,
        IPrimReportingService primReportingService)
    {
        _bonusRuleService = bonusRuleService;
        _primReportingService = primReportingService;
    }

    // Bonus Rule CRUD Endpoints

    [HttpPost("rules")]
    public async Task<IActionResult> CreateBonusRule([FromBody] CreateBonusRuleDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Prim kuralı adı gereklidir" });
            }

            if (!Enum.IsDefined(typeof(BonusCalculationType), dto.CalculationType))
            {
                return BadRequest(new { message = "Geçerli bir hesaplama tipi seçilmelidir" });
            }

            if (dto.Value <= 0)
            {
                return BadRequest(new { message = "Değer 0'dan büyük olmalıdır" });
            }

            var bonusRule = await _bonusRuleService.CreateBonusRuleAsync(dto);
            return CreatedAtAction(nameof(GetBonusRule), new { id = bonusRule.Id }, bonusRule);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Prim kuralı oluşturma başarısız: {ex.Message}" });
        }
    }

    [HttpGet("rules/{id}")]
    public async Task<IActionResult> GetBonusRule(int id)
    {
        try
        {
            var bonusRule = await _bonusRuleService.GetBonusRuleByIdAsync(id);
            if (bonusRule == null)
            {
                return NotFound(new { message = "Prim kuralı bulunamadı" });
            }

            return Ok(bonusRule);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Prim kuralı getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("rules")]
    public async Task<IActionResult> GetAllBonusRules([FromQuery] bool? activeOnly = null)
    {
        try
        {
            var bonusRules = activeOnly == true
                ? await _bonusRuleService.GetActiveBonusRulesAsync()
                : await _bonusRuleService.GetAllBonusRulesAsync();

            return Ok(bonusRules);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Prim kuralları getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("rules/package/{packageId}")]
    public async Task<IActionResult> GetBonusRulesByPackage(int packageId)
    {
        try
        {
            if (packageId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir paket ID'si gereklidir" });
            }

            var bonusRules = await _bonusRuleService.GetBonusRulesByPackageIdAsync(packageId);
            return Ok(bonusRules);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket prim kuralları getirme başarısız: {ex.Message}" });
        }
    }

    [HttpPut("rules/{id}")]
    public async Task<IActionResult> UpdateBonusRule(int id, [FromBody] UpdateBonusRuleDto dto)
    {
        try
        {
            if (id != dto.Id)
            {
                return BadRequest(new { message = "ID uyuşmazlığı" });
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Prim kuralı adı gereklidir" });
            }

            if (!Enum.IsDefined(typeof(BonusCalculationType), dto.CalculationType))
            {
                return BadRequest(new { message = "Geçerli bir hesaplama tipi seçilmelidir" });
            }

            if (dto.Value <= 0)
            {
                return BadRequest(new { message = "Değer 0'dan büyük olmalıdır" });
            }

            var bonusRule = await _bonusRuleService.UpdateBonusRuleAsync(dto);
            if (bonusRule == null)
            {
                return NotFound(new { message = "Prim kuralı bulunamadı" });
            }

            return Ok(bonusRule);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Prim kuralı güncelleme başarısız: {ex.Message}" });
        }
    }

    [HttpDelete("rules/{id}")]
    public async Task<IActionResult> DeleteBonusRule(int id)
    {
        try
        {
            var result = await _bonusRuleService.DeleteBonusRuleAsync(id);
            if (!result)
            {
                return BadRequest(new { message = "Prim kuralı silinemedi" });
            }

            return Ok(new { message = "Prim kuralı başarıyla silindi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Prim kuralı silme başarısız: {ex.Message}" });
        }
    }

    // Prim Reporting Endpoints

    [HttpGet("reports/trainer/{trainerId}")]
    public async Task<IActionResult> GetTrainerPrimReport(
        int trainerId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            if (trainerId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir eğitmen ID'si gereklidir" });
            }

            var start = startDate ?? DateTime.Today.AddMonths(-1);
            var end = endDate ?? DateTime.Today;

            if (start > end)
            {
                return BadRequest(new { message = "Başlangıç tarihi bitiş tarihinden önce olmalıdır" });
            }

            var report = await _primReportingService.GetTrainerPrimReportAsync(trainerId, start, end);
            return Ok(report);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Prim raporu getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("reports/trainer/{trainerId}/monthly")]
    public async Task<IActionResult> GetTrainerMonthlyPrimSummary(
        int trainerId,
        [FromQuery] int? year = null,
        [FromQuery] int? month = null)
    {
        try
        {
            if (trainerId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir eğitmen ID'si gereklidir" });
            }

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

            var summary = await _primReportingService.GetMonthlyPrimSummaryAsync(trainerId, targetYear, targetMonth);
            return Ok(summary);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Aylık prim özeti getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("reports/monthly")]
    public async Task<IActionResult> GetAllTrainersMonthlyPrimSummary(
        [FromQuery] int? year = null,
        [FromQuery] int? month = null)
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

            Console.WriteLine($"[BONUS CONTROLLER] Received request for year={targetYear}, month={targetMonth}");

            var summaries = await _primReportingService.GetAllTrainersMonthlyPrimSummaryAsync(targetYear, targetMonth);
            
            Console.WriteLine($"[BONUS CONTROLLER] Returning {summaries.Count} summaries");
            
            return Ok(summaries);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[BONUS CONTROLLER ERROR] {ex.Message}");
            return BadRequest(new { message = $"Tüm eğitmenler aylık prim özeti getirme başarısız: {ex.Message}" });
        }
    }

    [HttpPost("payments/{bonusId}/mark-paid")]
    public async Task<IActionResult> MarkPrimAsPaid(int bonusId)
    {
        try
        {
            if (bonusId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir prim ID'si gereklidir" });
            }

            var result = await _primReportingService.MarkPrimAsPaidAsync(bonusId);
            if (!result)
            {
                return NotFound(new { message = "Prim bulunamadı veya işaretlenemedi" });
            }

            return Ok(new { message = "Prim ödendi olarak işaretlendi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Prim ödeme işaretleme başarısız: {ex.Message}" });
        }
    }

    [HttpPost("payments/mark-paid-bulk")]
    public async Task<IActionResult> MarkMultiplePrimsAsPaid([FromBody] MarkPrimsAsPaidRequest request)
    {
        try
        {
            if (request.BonusIds == null || !request.BonusIds.Any())
            {
                return BadRequest(new { message = "En az bir prim ID'si gereklidir" });
            }

            var count = await _primReportingService.MarkMultiplePrimsAsPaidAsync(request.BonusIds);
            return Ok(new
            {
                message = $"{count} adet prim ödendi olarak işaretlendi",
                markedCount = count
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Toplu prim ödeme işaretleme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("debug/appointments")]
    public async Task<IActionResult> DebugAppointments([FromQuery] int trainerId = 2)
    {
        var context = HttpContext.RequestServices.GetRequiredService<SporSalonuRandevuSistemi.Infrastructure.Data.ApplicationDbContext>();
        
        var allAppointments = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(
            context.Appointments
                .Where(a => a.TrainerId == trainerId)
                .OrderByDescending(a => a.DateTime)
                .Take(20)
                .Select(a => new {
                    a.Id,
                    a.TrainerId,
                    a.DateTime,
                    Status = a.Status.ToString(),
                    StatusValue = (int)a.Status
                })
        );
        
        return Ok(new {
            trainerId,
            totalAppointments = allAppointments.Count,
            appointments = allAppointments
        });
    }
}

public class MarkPrimsAsPaidRequest
{
    public List<int> BonusIds { get; set; } = new();
}
