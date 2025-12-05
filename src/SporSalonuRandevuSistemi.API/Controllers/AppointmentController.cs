using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.API.Attributes;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentController : BaseController
{
    private readonly IAppointmentService _appointmentService;
    private readonly ICompensationService _compensationService;
    private readonly IAppointmentValidationService _validationService;

    public AppointmentController(
        IAppointmentService appointmentService,
        ICompensationService compensationService,
        IAppointmentValidationService validationService)
    {
        _appointmentService = appointmentService;
        _compensationService = compensationService;
        _validationService = validationService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto dto)
    {
        try
        {
            if (dto.CustomerId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir müşteri ID'si gereklidir" });
            }

            if (dto.TrainerId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir eğitmen ID'si gereklidir" });
            }

            if (dto.RoomId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir salon ID'si gereklidir" });
            }

            if (dto.DateTime == default)
            {
                return BadRequest(new { message = "Geçerli bir tarih ve saat giriniz" });
            }

            if (dto.DurationMinutes <= 0)
            {
                return BadRequest(new { message = "Ders süresi 0'dan büyük olmalıdır" });
            }

            var appointment = await _appointmentService.CreateAppointmentAsync(dto);
            return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, appointment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Randevu oluşturma başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Creates a compensation appointment using available credit.
    /// Requirements: 5.1, 5.2, 5.3, 5.5
    /// </summary>
    [HttpPost("compensation")]
    [TenantAuthorize("StudioAdmin")]
    public async Task<IActionResult> CreateCompensationAppointment([FromBody] CreateAppointmentDto dto)
    {
        try
        {
            if (dto.CustomerId <= 0)
            {
                return BadRequest(new { success = false, message = "Geçerli bir müşteri ID'si gereklidir" });
            }

            if (dto.TrainerId <= 0)
            {
                return BadRequest(new { success = false, message = "Geçerli bir eğitmen ID'si gereklidir" });
            }

            if (dto.RoomId <= 0)
            {
                return BadRequest(new { success = false, message = "Geçerli bir salon ID'si gereklidir" });
            }

            if (dto.DateTime == default)
            {
                return BadRequest(new { success = false, message = "Geçerli bir tarih ve saat giriniz" });
            }

            if (dto.DurationMinutes <= 0)
            {
                return BadRequest(new { success = false, message = "Ders süresi 0'dan büyük olmalıdır" });
            }

            var appointment = await _appointmentService.CreateCompensationAppointmentAsync(dto);

            return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, new 
            { 
                success = true,
                message = "Telafi randevusu başarıyla oluşturuldu",
                data = appointment 
            });
        }
        catch (InvalidOperationException ex)
        {
            // Handle specific business logic errors
            if (ex.Message.Contains("kullanılabilir telafi kredisi"))
            {
                return BadRequest(new { success = false, message = "Kullanılabilir telafi kredisi bulunamadı" });
            }
            else if (ex.Message.Contains("süresi dolmuş"))
            {
                return BadRequest(new { success = false, message = "Telafi kredisinin süresi dolmuş" });
            }
            else if (ex.Message.Contains("zaten kullanılmış"))
            {
                return BadRequest(new { success = false, message = "Bu telafi kredisi daha önce kullanılmış" });
            }
            
            return BadRequest(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"Telafi randevusu oluşturma başarısız: {ex.Message}" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAppointment(int id)
    {
        try
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return NotFound(new { message = "Randevu bulunamadı" });
            }

            return Ok(appointment);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Randevu getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAppointments(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? customerId = null,
        [FromQuery] int? trainerId = null,
        [FromQuery] int? roomId = null)
    {
        try
        {
            var start = startDate ?? DateTime.Today;
            var end = endDate ?? DateTime.Today.AddDays(7);

            if (start > end)
            {
                return BadRequest(new { message = "Başlangıç tarihi bitiş tarihinden önce olmalıdır" });
            }

            var appointments = await _appointmentService.GetAppointmentsByDateRangeAsync(start, end);

            // Apply filters
            if (customerId.HasValue)
            {
                appointments = appointments.Where(a => a.CustomerId == customerId.Value).ToList();
            }

            if (trainerId.HasValue)
            {
                appointments = appointments.Where(a => a.TrainerId == trainerId.Value).ToList();
            }

            if (roomId.HasValue)
            {
                appointments = appointments.Where(a => a.RoomId == roomId.Value).ToList();
            }

            return Ok(appointments);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Randevular getirme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Cancels an appointment and creates compensation credit.
    /// Requirements: 1.1, 2.1, 2.2, 2.3, 2.4
    /// </summary>
    [HttpPost("{id}/cancel")]
    [TenantAuthorize("StudioAdmin")]
    public async Task<IActionResult> CancelAppointment(int id)
    {
        try
        {
            var result = await _appointmentService.CancelAppointmentAsync(id);
            
            return Ok(new 
            { 
                success = result.Success,
                message = result.Message,
                compensationCredit = result.CompensationCredit
            });
        }
        catch (InvalidOperationException ex)
        {
            // Handle specific business logic errors
            if (ex.Message.Contains("bulunamadı"))
            {
                return NotFound(new { success = false, message = ex.Message });
            }
            else if (ex.Message.Contains("zaten iptal edilmiş"))
            {
                return BadRequest(new { success = false, message = "Bu randevu zaten iptal edilmiş" });
            }
            else if (ex.Message.Contains("Tamamlanmış"))
            {
                return BadRequest(new { success = false, message = "Tamamlanmış randevu iptal edilemez" });
            }
            else if (ex.Message.Contains("Maksimum telafi saati"))
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            
            return BadRequest(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"Randevu iptal etme başarısız: {ex.Message}" });
        }
    }

    [HttpPost("{id}/confirm-attendance")]
    public async Task<IActionResult> ConfirmAttendance(int id)
    {
        try
        {
            var result = await _appointmentService.ConfirmAttendanceAsync(id);
            if (!result)
            {
                return NotFound(new { message = "Randevu bulunamadı veya yoklama onaylanamadı" });
            }

            return Ok(new { message = "Yoklama başarıyla onaylandı" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Yoklama onaylama başarısız: {ex.Message}" });
        }
    }

    [HttpPost("{id}/mark-no-show")]
    public async Task<IActionResult> MarkNoShow(int id)
    {
        try
        {
            var result = await _appointmentService.MarkAsNoShowAsync(id);
            if (!result)
            {
                return NotFound(new { message = "Randevu bulunamadı" });
            }

            return Ok(new { message = "Randevu katılmadı olarak işaretlendi ve telafi kredisi oluşturuldu" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Katılmadı işaretleme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Gets active compensation credits for a customer.
    /// Requirements: 4.1, 4.2, 4.3
    /// </summary>
    [HttpGet("customer/{customerId}/compensation-credits")]
    [TenantAuthorize("StudioAdmin")]
    public async Task<IActionResult> GetCustomerCompensationCredits(int customerId)
    {
        try
        {
            if (customerId <= 0)
            {
                return BadRequest(new { success = false, message = "Geçerli bir müşteri ID'si gereklidir" });
            }

            var credits = await _compensationService.GetActiveCreditsAsync(customerId);
            
            return Ok(new 
            { 
                success = true,
                data = credits,
                count = credits.Count()
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"Telafi kredileri getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("customer/{customerId}/remaining-lessons")]
    public async Task<IActionResult> GetRemainingLessons(int customerId)
    {
        try
        {
            if (customerId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir müşteri ID'si gereklidir" });
            }

            var remainingLessons = await _appointmentService.GetRemainingWeeklyLessonsAsync(customerId);
            return Ok(new { remainingLessons = remainingLessons });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Kalan ders sayısı getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("trainer-availability")]
    public async Task<IActionResult> GetTrainerAvailability([FromQuery] DateTime dateTime)
    {
        try
        {
            if (dateTime == default)
            {
                return BadRequest(new { message = "Geçerli bir tarih ve saat giriniz" });
            }

            var availability = await _appointmentService.GetTrainerAvailabilityAsync(dateTime);
            return Ok(availability);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Eğitmen müsaitlik bilgisi getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("customer/{customerId}/suggested-lesson-days")]
    [AllowAnonymous] // Temporary for testing
    public async Task<IActionResult> GetSuggestedLessonDays(int customerId, [FromQuery] DateTime? weekDate = null)
    {
        try
        {
            if (customerId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir müşteri ID'si gereklidir" });
            }

            var targetDate = weekDate ?? DateTime.Today;
            var suggestedDays = await _validationService.GetSuggestedLessonDaysAsync(customerId, targetDate);
            
            return Ok(new 
            { 
                customerId = customerId,
                weekDate = targetDate,
                suggestedDays = suggestedDays.Select(d => new 
                {
                    dayOfWeek = (int)d,
                    dayName = d.ToString()
                }).ToList()
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Önerilen ders günleri getirme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Gets cancelled appointments report with optional date range filtering.
    /// Requirements: 7.1, 7.2
    /// </summary>
    [HttpGet("reports/cancelled")]
    [TenantAuthorize("StudioAdmin")]
    public async Task<IActionResult> GetCancelledAppointmentsReport(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var report = await _compensationService.GetCancelledAppointmentsReportAsync(startDate, endDate);
            
            return Ok(new 
            { 
                success = true,
                data = report,
                count = report.Count()
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"İptal raporu getirme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Gets compensation credits grouped by status (active, used, expired).
    /// Requirements: 7.3
    /// </summary>
    [HttpGet("reports/compensation-credits-grouped")]
    [TenantAuthorize("StudioAdmin")]
    public async Task<IActionResult> GetCompensationCreditsGrouped([FromQuery] int? customerId = null)
    {
        try
        {
            var grouped = await _compensationService.GetCompensationCreditsGroupedAsync(customerId);
            
            return Ok(new 
            { 
                success = true,
                data = grouped
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"Telafi kredileri raporu getirme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Gets compensation credit statistics.
    /// Requirements: 7.4
    /// </summary>
    [HttpGet("reports/compensation-statistics")]
    [TenantAuthorize("StudioAdmin")]
    public async Task<IActionResult> GetCompensationStatistics(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var statistics = await _compensationService.GetCompensationStatisticsAsync(startDate, endDate);
            
            return Ok(new 
            { 
                success = true,
                data = statistics
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = $"Telafi istatistikleri getirme başarısız: {ex.Message}" });
        }
    }
}
