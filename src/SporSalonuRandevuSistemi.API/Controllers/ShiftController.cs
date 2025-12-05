using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using System.Diagnostics;
using System.Net;

namespace SporSalonuRandevuSistemi.API.Controllers;

/// <summary>
/// Vardiya tanımları ve atamalarını yönetir
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class ShiftController : BaseController
{
    private readonly IShiftDefinitionService _shiftDefinitionService;
    private readonly IShiftAssignmentService _shiftAssignmentService;
    private readonly ILogger<ShiftController> _logger;

    public ShiftController(
        IShiftDefinitionService shiftDefinitionService,
        IShiftAssignmentService shiftAssignmentService,
        ILogger<ShiftController> logger)
    {
        _shiftDefinitionService = shiftDefinitionService;
        _shiftAssignmentService = shiftAssignmentService;
        _logger = logger;
    }

    // Shift Definition Endpoints

    /// <summary>
    /// Yeni vardiya tanımı oluşturur
    /// </summary>
    /// <remarks>
    /// Vardiya tanımı, eğitmenlerin çalışma saatlerini belirler (örn: Sabahçı, Öğlenci, Akşamcı).
    /// 
    /// **Örnek İstek:**
    /// 
    ///     POST /api/shift/definitions
    ///     {
    ///       "name": "Sabahçı",
    ///       "startTime": "08:00:00",
    ///       "endTime": "16:00:00"
    ///     }
    /// 
    /// </remarks>
    /// <param name="dto">Vardiya tanım bilgileri</param>
    /// <returns>Oluşturulan vardiya tanımı</returns>
    /// <response code="201">Vardiya tanımı başarıyla oluşturuldu</response>
    /// <response code="400">Geçersiz istek - Vardiya adı boş veya başlangıç saati bitiş saatinden sonra</response>
    /// <response code="401">Yetkilendirme hatası</response>
    [HttpPost("definitions")]
    [Authorize(Roles = "StudioAdmin")]
    [ProducesResponseType(typeof(ShiftDefinitionDto), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
    public async Task<IActionResult> CreateShiftDefinition([FromBody] CreateShiftDefinitionDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Vardiya adı gereklidir" });
            }

            if (dto.StartTime >= dto.EndTime)
            {
                return BadRequest(new { message = "Başlangıç saati bitiş saatinden önce olmalıdır" });
            }

            var shift = await _shiftDefinitionService.CreateShiftDefinitionAsync(dto);
            return CreatedAtAction(nameof(GetShiftDefinition), new { id = shift.Id }, shift);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Vardiya tanımı oluşturma başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Belirtilen ID'ye sahip vardiya tanımını getirir
    /// </summary>
    /// <param name="id">Vardiya tanım ID</param>
    /// <returns>Vardiya tanımı</returns>
    /// <response code="200">Vardiya tanımı başarıyla getirildi</response>
    /// <response code="400">Geçersiz istek</response>
    /// <response code="404">Vardiya tanımı bulunamadı</response>
    [HttpGet("definitions/{id}")]
    [Authorize(Roles = "StudioAdmin")]
    [ProducesResponseType(typeof(ShiftDefinitionDto), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> GetShiftDefinition(int id)
    {
        try
        {
            var shift = await _shiftDefinitionService.GetShiftDefinitionByIdAsync(id);
            if (shift == null)
            {
                return NotFound(new { message = "Vardiya tanımı bulunamadı" });
            }

            return Ok(shift);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Vardiya tanımı getirme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Tenant'a ait tüm vardiya tanımlarını getirir
    /// </summary>
    /// <remarks>
    /// Vardiya tanımları ID sırasına göre sıralanmış olarak döner.
    /// </remarks>
    /// <returns>Vardiya tanımları listesi</returns>
    /// <response code="200">Vardiya tanımları başarıyla getirildi</response>
    /// <response code="400">Geçersiz istek</response>
    [HttpGet("definitions")]
    [Authorize(Roles = "StudioAdmin")]
    [ProducesResponseType(typeof(IEnumerable<ShiftDefinitionDto>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetAllShiftDefinitions()
    {
        try
        {
            var shifts = await _shiftDefinitionService.GetAllShiftDefinitionsAsync();
            return Ok(shifts);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Vardiya tanımları getirme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Vardiya tanımını günceller
    /// </summary>
    /// <remarks>
    /// **Örnek İstek:**
    /// 
    ///     PUT /api/shift/definitions/1
    ///     {
    ///       "name": "Sabahçı (Güncellenmiş)",
    ///       "startTime": "09:00:00",
    ///       "endTime": "17:00:00"
    ///     }
    /// 
    /// </remarks>
    /// <param name="id">Vardiya tanım ID</param>
    /// <param name="dto">Güncellenmiş vardiya tanım bilgileri</param>
    /// <returns>Güncellenmiş vardiya tanımı</returns>
    /// <response code="200">Vardiya tanımı başarıyla güncellendi</response>
    /// <response code="400">Geçersiz istek - Vardiya adı boş veya başlangıç saati bitiş saatinden sonra</response>
    /// <response code="404">Vardiya tanımı bulunamadı</response>
    [HttpPut("definitions/{id}")]
    [Authorize(Roles = "StudioAdmin")]
    [ProducesResponseType(typeof(ShiftDefinitionDto), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> UpdateShiftDefinition(int id, [FromBody] UpdateShiftDefinitionDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Vardiya adı gereklidir" });
            }

            if (dto.StartTime >= dto.EndTime)
            {
                return BadRequest(new { message = "Başlangıç saati bitiş saatinden önce olmalıdır" });
            }

            var shift = await _shiftDefinitionService.UpdateShiftDefinitionAsync(id, dto);
            if (shift == null)
            {
                return NotFound(new { message = "Vardiya tanımı bulunamadı" });
            }

            return Ok(shift);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Vardiya tanımı güncelleme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Vardiya tanımını siler
    /// </summary>
    /// <remarks>
    /// Aktif atamaları olan vardiya tanımları silinemez.
    /// </remarks>
    /// <param name="id">Vardiya tanım ID</param>
    /// <returns>Silme sonucu</returns>
    /// <response code="200">Vardiya tanımı başarıyla silindi</response>
    /// <response code="400">Geçersiz istek - Vardiya tanımının aktif atamaları var</response>
    [HttpDelete("definitions/{id}")]
    [Authorize(Roles = "StudioAdmin")]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> DeleteShiftDefinition(int id)
    {
        try
        {
            var result = await _shiftDefinitionService.DeleteShiftDefinitionAsync(id);
            if (!result)
            {
                return BadRequest(new { message = "Vardiya tanımı silinemedi. Aktif atamaları olabilir." });
            }

            return Ok(new { message = "Vardiya tanımı başarıyla silindi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Vardiya tanımı silme başarısız: {ex.Message}" });
        }
    }

    // Shift Assignment Endpoints

    /// <summary>
    /// Eğitmene aylık vardiya ataması yapar
    /// </summary>
    /// <remarks>
    /// Bu endpoint, belirtilen eğitmene bir ay boyunca vardiya ataması yapar.
    /// 
    /// **Otomatik Rotasyon:**
    /// - UseRotation=true olduğunda, sistem haftalık olarak vardiyaları döngüsel şekilde atar
    /// - İlk hafta başlangıç vardiyası ile başlar, sonraki haftalarda sırayla diğer vardiyalar atanır
    /// - Tatil günleri ve Pazar günleri atlanır
    /// - Hafta hesaplaması Pazartesi bazlıdır
    /// 
    /// **Manuel Atama:**
    /// - UseRotation=false veya belirtilmediğinde, mevcut atama mantığı kullanılır
    /// 
    /// **Mevcut Atamalar:**
    /// - Aynı eğitmen için aynı aydaki mevcut atamalar silinir ve yenileri oluşturulur
    /// - Diğer eğitmenlerin atamaları etkilenmez
    /// 
    /// **Örnek İstek (Rotasyon ile):**
    /// 
    ///     POST /api/shift/assignments/monthly
    ///     {
    ///       "trainerId": 5,
    ///       "year": 2024,
    ///       "month": 12,
    ///       "useRotation": true,
    ///       "startingShiftId": 1
    ///     }
    /// 
    /// **Örnek İstek (Manuel):**
    /// 
    ///     POST /api/shift/assignments/monthly
    ///     {
    ///       "trainerId": 5,
    ///       "year": 2024,
    ///       "month": 12,
    ///       "useRotation": false
    ///     }
    /// 
    /// **Örnek Başarılı Yanıt:**
    /// 
    ///     {
    ///       "message": "Aylık vardiya ataması başarılı",
    ///       "count": 22,
    ///       "assignments": [
    ///         {
    ///           "id": 101,
    ///           "trainerId": 5,
    ///           "shiftDefinitionId": 1,
    ///           "date": "2024-12-02T00:00:00",
    ///           "shiftName": "Sabahçı",
    ///           "startTime": "08:00:00",
    ///           "endTime": "16:00:00"
    ///         }
    ///       ]
    ///     }
    /// 
    /// **Hata Kodları:**
    /// - 400: Atama bilgileri gereklidir
    /// - 400: Geçerli bir eğitmen ID'si gereklidir
    /// - 400: Geçerli bir yıl giriniz (2020-2100)
    /// - 400: Ay 1-12 arasında olmalıdır
    /// - 400: Rotasyon için başlangıç vardiyası seçilmelidir
    /// - 400: Belirtilen eğitmen bulunamadı
    /// - 400: Belirtilen vardiya tanımı bulunamadı
    /// - 400: Tenant bilgisi gereklidir
    /// - 400: Bu tenant için vardiya tanımı bulunmamaktadır
    /// - 500: Aylık vardiya ataması başarısız (beklenmeyen hata)
    /// 
    /// </remarks>
    /// <param name="dto">Aylık vardiya atama bilgileri</param>
    /// <returns>Oluşturulan vardiya atamaları listesi</returns>
    /// <response code="200">Vardiya ataması başarılı</response>
    /// <response code="400">Geçersiz istek veya validasyon hatası</response>
    /// <response code="401">Yetkilendirme hatası</response>
    /// <response code="500">Sunucu hatası</response>
    [HttpPost("assignments/monthly")]
    [Authorize(Roles = "StudioAdmin")]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> AssignMonthlyShifts([FromBody] AssignMonthlyShiftsDto dto)
    {
        var stopwatch = Stopwatch.StartNew();
        var userId = User?.Identity?.Name ?? "Unknown";

        _logger.LogInformation(
            "API Request: POST /api/shift/assignments/monthly. User: {User}, TrainerId: {TrainerId}, Year: {Year}, Month: {Month}, UseRotation: {UseRotation}",
            userId, dto?.TrainerId, dto?.Year, dto?.Month, dto?.UseRotation);

        try
        {
            if (dto == null)
            {
                _logger.LogWarning("API Request failed: DTO is null. User: {User}", userId);
                return BadRequest(new { message = "Atama bilgileri gereklidir" });
            }

            if (dto.TrainerId <= 0)
            {
                _logger.LogWarning("API Request failed: Invalid TrainerId. User: {User}, TrainerId: {TrainerId}", userId, dto.TrainerId);
                return BadRequest(new { message = "Geçerli bir eğitmen ID'si gereklidir" });
            }

            if (dto.Year < 2020 || dto.Year > 2100)
            {
                _logger.LogWarning("API Request failed: Invalid Year. User: {User}, Year: {Year}", userId, dto.Year);
                return BadRequest(new { message = "Geçerli bir yıl giriniz (2020-2100)" });
            }

            if (dto.Month < 1 || dto.Month > 12)
            {
                _logger.LogWarning("API Request failed: Invalid Month. User: {User}, Month: {Month}", userId, dto.Month);
                return BadRequest(new { message = "Ay 1-12 arasında olmalıdır" });
            }

            if (dto.UseRotation && !dto.StartingShiftId.HasValue)
            {
                _logger.LogWarning("API Request failed: Rotation enabled but no starting shift. User: {User}", userId);
                return BadRequest(new { message = "Rotasyon için başlangıç vardiyası seçilmelidir" });
            }

            var assignments = await _shiftAssignmentService.AssignMonthlyShiftsAsync(dto);

            stopwatch.Stop();
            _logger.LogInformation(
                "API Request successful: POST /api/shift/assignments/monthly. User: {User}, TrainerId: {TrainerId}, Year: {Year}, Month: {Month}, AssignmentCount: {AssignmentCount}, Duration: {Duration}ms",
                userId, dto.TrainerId, dto.Year, dto.Month, assignments.Count(), stopwatch.ElapsedMilliseconds);

            return Ok(new
            {
                message = "Aylık vardiya ataması başarılı",
                count = assignments.Count(),
                assignments = assignments
            });
        }
        catch (ArgumentException ex)
        {
            stopwatch.Stop();
            _logger.LogWarning(ex,
                "API Request failed (Validation Error): POST /api/shift/assignments/monthly. User: {User}, Duration: {Duration}ms, Error: {ErrorMessage}",
                userId, stopwatch.ElapsedMilliseconds, ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            stopwatch.Stop();
            _logger.LogWarning(ex,
                "API Request failed (Business Logic Error): POST /api/shift/assignments/monthly. User: {User}, Duration: {Duration}ms, Error: {ErrorMessage}",
                userId, stopwatch.ElapsedMilliseconds, ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex,
                "API Request failed (Unexpected Error): POST /api/shift/assignments/monthly. User: {User}, Duration: {Duration}ms, Error: {ErrorMessage}",
                userId, stopwatch.ElapsedMilliseconds, ex.Message);
            return StatusCode(500, new { message = $"Aylık vardiya ataması başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Eğitmenin belirtilen tarih aralığındaki vardiyalarını getirir
    /// </summary>
    /// <remarks>
    /// **Örnek İstek:**
    /// 
    ///     GET /api/shift/assignments/trainer/5?startDate=2024-12-01&amp;endDate=2024-12-31
    /// 
    /// **Örnek Yanıt:**
    /// 
    ///     [
    ///       {
    ///         "id": 101,
    ///         "trainerId": 5,
    ///         "shiftDefinitionId": 1,
    ///         "date": "2024-12-02T00:00:00",
    ///         "isHoliday": false,
    ///         "isOvertimeWork": false,
    ///         "shiftName": "Sabahçı",
    ///         "startTime": "08:00:00",
    ///         "endTime": "16:00:00"
    ///       }
    ///     ]
    /// 
    /// **Hata Kodları:**
    /// - 400: Geçerli bir eğitmen ID'si gereklidir
    /// - 400: Başlangıç tarihi bitiş tarihinden önce olmalıdır
    /// 
    /// </remarks>
    /// <param name="trainerId">Eğitmen ID</param>
    /// <param name="startDate">Başlangıç tarihi (opsiyonel, varsayılan: bugün)</param>
    /// <param name="endDate">Bitiş tarihi (opsiyonel, varsayılan: 1 ay sonra)</param>
    /// <returns>Vardiya atamaları listesi</returns>
    /// <response code="200">Vardiyalar başarıyla getirildi</response>
    /// <response code="400">Geçersiz istek</response>
    [HttpGet("assignments/trainer/{trainerId}")]
    [Authorize(Roles = "StudioAdmin,Trainer")]
    [ProducesResponseType(typeof(IEnumerable<ShiftAssignmentDto>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetTrainerShifts(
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

            var start = startDate ?? DateTime.Today;
            var end = endDate ?? DateTime.Today.AddMonths(1);

            if (start > end)
            {
                return BadRequest(new { message = "Başlangıç tarihi bitiş tarihinden önce olmalıdır" });
            }

            var shifts = await _shiftAssignmentService.GetTrainerShiftsAsync(trainerId, start, end);
            return Ok(shifts);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Eğitmen vardiyaları getirme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Eğitmenin belirtilen tarihteki vardiyasını getirir
    /// </summary>
    /// <remarks>
    /// **Örnek İstek:**
    /// 
    ///     GET /api/shift/assignments/trainer/5/date/2024-12-15
    /// 
    /// **Hata Kodları:**
    /// - 400: Geçerli bir eğitmen ID'si gereklidir
    /// - 404: Bu tarih için vardiya ataması bulunamadı
    /// 
    /// </remarks>
    /// <param name="trainerId">Eğitmen ID</param>
    /// <param name="date">Tarih</param>
    /// <returns>Vardiya ataması</returns>
    /// <response code="200">Vardiya başarıyla getirildi</response>
    /// <response code="400">Geçersiz istek</response>
    /// <response code="404">Vardiya bulunamadı</response>
    [HttpGet("assignments/trainer/{trainerId}/date/{date}")]
    [ProducesResponseType(typeof(ShiftAssignmentDto), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> GetTrainerShiftForDate(int trainerId, DateTime date)
    {
        try
        {
            if (trainerId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir eğitmen ID'si gereklidir" });
            }

            var shift = await _shiftAssignmentService.GetTrainerShiftForDateAsync(trainerId, date);
            if (shift == null)
            {
                return NotFound(new { message = "Bu tarih için vardiya ataması bulunamadı" });
            }

            return Ok(shift);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Vardiya ataması getirme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Manuel vardiya ataması oluşturur
    /// </summary>
    /// <remarks>
    /// Stüdyo yöneticisi belirli bir eğitmene, belirli bir tarihe manuel olarak vardiya ataması yapabilir.
    /// 
    /// **Örnek İstek:**
    /// 
    ///     POST /api/shift/assignments
    ///     {
    ///       "trainerId": 5,
    ///       "shiftDefinitionId": 2,
    ///       "date": "2024-12-20T00:00:00",
    ///       "isHoliday": false,
    ///       "isOvertimeWork": false
    ///     }
    /// 
    /// **Hata Kodları:**
    /// - 400: Eğitmen ID gereklidir
    /// - 400: Vardiya tanım ID gereklidir
    /// - 400: Tarih gereklidir
    /// - 400: Belirtilen eğitmen bulunamadı
    /// - 400: Belirtilen vardiya tanımı bulunamadı
    /// - 400: Bu eğitmen için bu tarihte zaten bir vardiya ataması bulunmaktadır
    /// 
    /// </remarks>
    /// <param name="dto">Vardiya atama bilgileri</param>
    /// <returns>Oluşturulan vardiya ataması</returns>
    /// <response code="201">Vardiya ataması başarıyla oluşturuldu</response>
    /// <response code="400">Geçersiz istek</response>
    [HttpPost("assignments")]
    [Authorize(Roles = "StudioAdmin")]
    [ProducesResponseType(typeof(ShiftAssignmentDto), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> CreateShiftAssignment([FromBody] CreateShiftAssignmentDto dto)
    {
        try
        {
            var assignment = await _shiftAssignmentService.CreateShiftAssignmentAsync(dto);
            return CreatedAtAction(nameof(GetShiftAssignment), new { id = assignment.Id }, assignment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Vardiya ataması oluşturma başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Belirtilen ID'ye sahip vardiya atamasını getirir
    /// </summary>
    /// <param name="id">Vardiya atama ID</param>
    /// <returns>Vardiya ataması</returns>
    /// <response code="200">Vardiya ataması başarıyla getirildi</response>
    /// <response code="404">Vardiya ataması bulunamadı</response>
    [HttpGet("assignments/{id}")]
    [Authorize(Roles = "StudioAdmin")]
    [ProducesResponseType(typeof(ShiftAssignmentDto), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> GetShiftAssignment(int id)
    {
        try
        {
            var assignment = await _shiftAssignmentService.GetShiftAssignmentByIdAsync(id);
            if (assignment == null)
            {
                return NotFound(new { message = "Vardiya ataması bulunamadı" });
            }

            return Ok(assignment);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Vardiya ataması getirme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Vardiya atamasını günceller
    /// </summary>
    /// <remarks>
    /// Stüdyo yöneticisi mevcut bir vardiya atamasını düzenleyebilir (vardiya değişikliği, tarih değişikliği vb.).
    /// 
    /// **Örnek İstek:**
    /// 
    ///     PUT /api/shift/assignments/101
    ///     {
    ///       "shiftDefinitionId": 3,
    ///       "date": "2024-12-21T00:00:00",
    ///       "isHoliday": false,
    ///       "isOvertimeWork": true
    ///     }
    /// 
    /// **Hata Kodları:**
    /// - 400: Vardiya tanım ID gereklidir
    /// - 400: Belirtilen vardiya tanımı bulunamadı
    /// - 400: Yeni tarih için zaten vardiya ataması var
    /// - 404: Vardiya ataması bulunamadı
    /// 
    /// </remarks>
    /// <param name="id">Atama ID</param>
    /// <param name="dto">Güncellenmiş vardiya atama bilgileri</param>
    /// <returns>Güncellenmiş vardiya ataması</returns>
    /// <response code="200">Vardiya ataması başarıyla güncellendi</response>
    /// <response code="400">Geçersiz istek</response>
    /// <response code="404">Vardiya ataması bulunamadı</response>
    [HttpPut("assignments/{id}")]
    [Authorize(Roles = "StudioAdmin")]
    [ProducesResponseType(typeof(ShiftAssignmentDto), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> UpdateShiftAssignment(int id, [FromBody] UpdateShiftAssignmentDto dto)
    {
        try
        {
            var assignment = await _shiftAssignmentService.UpdateShiftAssignmentAsync(id, dto);
            if (assignment == null)
            {
                return NotFound(new { message = "Vardiya ataması bulunamadı" });
            }

            return Ok(assignment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Vardiya ataması güncelleme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Vardiya atamasını siler
    /// </summary>
    /// <remarks>
    /// **Örnek İstek:**
    /// 
    ///     DELETE /api/shift/assignments/101
    /// 
    /// **Hata Kodları:**
    /// - 400: Geçerli bir atama ID'si gereklidir
    /// - 404: Vardiya ataması bulunamadı
    /// 
    /// </remarks>
    /// <param name="id">Atama ID</param>
    /// <returns>Silme sonucu</returns>
    /// <response code="200">Vardiya ataması başarıyla silindi</response>
    /// <response code="400">Geçersiz istek</response>
    /// <response code="404">Vardiya ataması bulunamadı</response>
    [HttpDelete("assignments/{id}")]
    [Authorize(Roles = "StudioAdmin")]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> DeleteShiftAssignment(int id)
    {
        try
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Geçerli bir atama ID'si gereklidir" });
            }

            var result = await _shiftAssignmentService.DeleteShiftAssignmentAsync(id);
            if (!result)
            {
                return NotFound(new { message = "Vardiya ataması bulunamadı" });
            }

            return Ok(new { message = "Vardiya ataması başarıyla silindi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Vardiya ataması silme başarısız: {ex.Message}" });
        }
    }
}
