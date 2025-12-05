using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomerController : BaseController
{
    private readonly ICustomerService _customerService;
    private readonly ICustomerReportingService _customerReportingService;

    public CustomerController(
        ICustomerService customerService,
        ICustomerReportingService customerReportingService)
    {
        _customerService = customerService;
        _customerReportingService = customerReportingService;
    }

    [HttpPost]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName))
            {
                return BadRequest(new { message = "Ad gereklidir" });
            }

            if (string.IsNullOrWhiteSpace(dto.LastName))
            {
                return BadRequest(new { message = "Soyad gereklidir" });
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                return BadRequest(new { message = "E-posta gereklidir" });
            }

            if (!Enum.IsDefined(typeof(CustomerLevel), dto.Level))
            {
                return BadRequest(new { message = "Geçerli bir seviye seçilmelidir" });
            }

            var customer = await _customerService.CreateCustomerAsync(dto);
            return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Müşteri oluşturma başarısız: {ex.Message}" });
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> GetCustomer(int id)
    {
        try
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Müşteri bulunamadı" });
            }

            return Ok(customer);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Müşteri getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> GetAllCustomers([FromQuery] bool? activeOnly = null, [FromQuery] CustomerLevel? level = null)
    {
        try
        {
            var customers = activeOnly == true
                ? await _customerService.GetActiveCustomersAsync()
                : await _customerService.GetAllCustomersAsync();

            // Filter by level if specified
            if (level.HasValue)
            {
                customers = customers.Where(c => c.Level == level.Value).ToList();
            }

            return Ok(customers);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Müşteriler getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("me")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyCustomerInfo()
    {
        try
        {
            var userId = CurrentUserId;
            var customer = await _customerService.GetCustomerByUserIdAsync(userId);
            
            if (customer == null)
            {
                return NotFound(new { message = "Müşteri bilgisi bulunamadı" });
            }

            return Ok(customer);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Müşteri bilgisi getirme başarısız: {ex.Message}" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> UpdateCustomer(int id, [FromBody] UpdateCustomerDto dto)
    {
        try
        {
            if (id != dto.Id)
            {
                return BadRequest(new { message = "ID uyuşmazlığı" });
            }

            if (string.IsNullOrWhiteSpace(dto.FirstName))
            {
                return BadRequest(new { message = "Ad gereklidir" });
            }

            if (string.IsNullOrWhiteSpace(dto.LastName))
            {
                return BadRequest(new { message = "Soyad gereklidir" });
            }

            if (!Enum.IsDefined(typeof(CustomerLevel), dto.Level))
            {
                return BadRequest(new { message = "Geçerli bir seviye seçilmelidir" });
            }

            var customer = await _customerService.UpdateCustomerAsync(dto);
            if (customer == null)
            {
                return NotFound(new { message = "Müşteri bulunamadı" });
            }

            return Ok(customer);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Müşteri güncelleme başarısız: {ex.Message}" });
        }
    }

    [HttpPut("{id}/level")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> UpdateCustomerLevel(int id, [FromBody] UpdateCustomerLevelRequest request)
    {
        try
        {
            if (!Enum.IsDefined(typeof(CustomerLevel), request.Level))
            {
                return BadRequest(new { message = "Geçerli bir seviye seçilmelidir" });
            }

            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Müşteri bulunamadı" });
            }

            var updateDto = new UpdateCustomerDto
            {
                Id = id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                Level = request.Level
            };

            var updatedCustomer = await _customerService.UpdateCustomerAsync(updateDto);
            return Ok(updatedCustomer);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Müşteri seviye güncelleme başarısız: {ex.Message}" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        try
        {
            var result = await _customerService.DeleteCustomerAsync(id);
            if (!result)
            {
                return BadRequest(new { message = "Müşteri silinemedi. Aktif randevuları olabilir." });
            }

            return Ok(new { message = "Müşteri başarıyla silindi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Müşteri silme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("{id}/has-active-package")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> HasActivePackage(int id)
    {
        try
        {
            var hasPackage = await _customerService.HasActivePackageAsync(id);
            return Ok(new { customerId = id, hasActivePackage = hasPackage });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket kontrolü başarısız: {ex.Message}" });
        }
    }

    // Customer Reporting Endpoints

    [HttpGet("reports/with-seviye")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> GetCustomersWithSeviye(
        [FromQuery] CustomerLevel? seviyeFilter = null,
        [FromQuery] bool? activeOnly = null,
        [FromQuery] string sortBy = "FullName",
        [FromQuery] bool ascending = true)
    {
        try
        {
            var customers = await _customerReportingService.GetCustomersWithSeviyeAsync(
                seviyeFilter, activeOnly, sortBy, ascending);
            return Ok(customers);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Müşteri raporu getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("reports/analytics")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> GetSeviyeAnalytics()
    {
        try
        {
            var analytics = await _customerReportingService.GetSeviyeAnalyticsAsync();
            return Ok(analytics);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Seviye analizleri getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("reports/analytics/{seviye}")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> GetSeviyeAnalyticsBySeviye(CustomerLevel seviye)
    {
        try
        {
            if (!Enum.IsDefined(typeof(CustomerLevel), seviye))
            {
                return BadRequest(new { message = "Geçerli bir seviye seçilmelidir" });
            }

            var analytics = await _customerReportingService.GetSeviyeAnalyticsBySeviyeAsync(seviye);
            return Ok(analytics);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Seviye analizi getirme başarısız: {ex.Message}" });
        }
    }

    /// <summary>
    /// Paketi bitmek üzere olan müşterileri getirir (7 gün veya daha az kalan)
    /// </summary>
    /// <remarks>
    /// Bu endpoint, eğitim paketi bitiş tarihine 7 gün veya daha az kalmış olan
    /// aktif müşterileri listeler. Dashboard'da uyarı amaçlı kullanılır.
    /// 
    /// **Örnek Yanıt:**
    /// 
    ///     [
    ///       {
    ///         "customerPackageId": 15,
    ///         "customerId": 5,
    ///         "customerName": "Ahmet Yılmaz",
    ///         "phoneNumber": "555-1234",
    ///         "packageId": 2,
    ///         "packageName": "Aylık Paket",
    ///         "startDate": "2024-11-01T00:00:00",
    ///         "endDate": "2024-12-05T00:00:00",
    ///         "daysRemaining": 5,
    ///         "remainingLessons": 3,
    ///         "totalLessons": 12
    ///       }
    ///     ]
    /// 
    /// </remarks>
    /// <param name="daysThreshold">Kaç gün kala uyarı verileceği (varsayılan: 7)</param>
    /// <returns>Paketi bitmek üzere olan müşteriler listesi</returns>
    /// <response code="200">Liste başarıyla getirildi</response>
    /// <response code="400">Geçersiz istek</response>
    [HttpGet("expiring-packages")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> GetExpiringPackages([FromQuery] int daysThreshold = 7)
    {
        try
        {
            var expiringPackages = await _customerService.GetExpiringPackagesAsync(daysThreshold);
            return Ok(expiringPackages);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paketi bitmek üzere olan müşteriler getirilemedi: {ex.Message}" });
        }
    }

    /// <summary>
    /// Müşteri paketinin bittiğini onaylar ve pasif hale getirir
    /// </summary>
    /// <remarks>
    /// Bu endpoint, süresi dolan bir müşteri paketini pasif hale getirir (IsActive = false).
    /// Paket veritabanında kalır ancak artık aktif paket olarak görünmez.
    /// 
    /// **Örnek İstek:**
    /// 
    ///     POST /api/customer/packages/15/confirm-expiration
    /// 
    /// </remarks>
    /// <param name="customerPackageId">Müşteri paket ID'si</param>
    /// <returns>İşlem sonucu</returns>
    /// <response code="200">Paket başarıyla pasif hale getirildi</response>
    /// <response code="404">Paket bulunamadı</response>
    /// <response code="400">Geçersiz istek</response>
    [HttpPost("packages/{customerPackageId}/confirm-expiration")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> ConfirmPackageExpiration(int customerPackageId)
    {
        try
        {
            var result = await _customerService.ConfirmPackageExpirationAsync(customerPackageId);
            if (!result)
            {
                return NotFound(new { message = "Müşteri paketi bulunamadı" });
            }

            return Ok(new { message = "Paket bitişi başarıyla onaylandı" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket bitişi onaylanamadı: {ex.Message}" });
        }
    }

    /// <summary>
    /// Müşteri paketini uzatır
    /// </summary>
    /// <remarks>
    /// Bu endpoint, bir müşteri paketinin bitiş tarihini seçilen eğitim paketinin süresi kadar uzatır.
    /// 
    /// **Örnek İstek:**
    /// 
    ///     POST /api/customer/packages/15/extend
    ///     {
    ///       "educationPackageId": 2
    ///     }
    /// 
    /// **Örnek Yanıt:**
    /// 
    ///     {
    ///       "message": "Paket 'Aylık Paket' ile uzatıldı (30 gün)",
    ///       "newEndDate": "2025-01-15T00:00:00",
    ///       "extensionDays": 30
    ///     }
    /// 
    /// </remarks>
    /// <param name="customerPackageId">Müşteri paket ID'si</param>
    /// <param name="dto">Uzatma bilgileri (seçilen paket ID'si)</param>
    /// <returns>İşlem sonucu ve yeni bitiş tarihi</returns>
    /// <response code="200">Paket başarıyla uzatıldı</response>
    /// <response code="404">Paket bulunamadı</response>
    /// <response code="400">Geçersiz istek</response>
    [HttpPost("packages/{customerPackageId}/extend")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> ExtendPackage(int customerPackageId, [FromBody] ExtendPackageDto dto)
    {
        try
        {
            var result = await _customerService.ExtendPackageAsync(customerPackageId, dto.EducationPackageId);
            if (result == null)
            {
                return NotFound(new { message = "Müşteri paketi veya eğitim paketi bulunamadı" });
            }

            return Ok(new 
            { 
                message = $"Paket '{result.PackageName}' ile uzatıldı ({result.ExtensionDays} gün)",
                newEndDate = result.NewEndDate,
                extensionDays = result.ExtensionDays
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket uzatılamadı: {ex.Message}" });
        }
    }
}

public class UpdateCustomerLevelRequest
{
    public CustomerLevel Level { get; set; }
}
