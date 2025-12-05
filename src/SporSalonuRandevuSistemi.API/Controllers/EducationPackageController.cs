using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EducationPackageController : BaseController
{
    private readonly IEducationPackageService _packageService;
    private readonly ICustomerService _customerService;

    public EducationPackageController(
        IEducationPackageService packageService,
        ICustomerService customerService)
    {
        _packageService = packageService;
        _customerService = customerService;
    }

    // Package CRUD Endpoints

    [HttpPost]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> CreatePackage([FromBody] CreateEducationPackageDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Paket adı gereklidir" });
            }

            if (dto.WeeklyLessonCount <= 0)
            {
                return BadRequest(new { message = "Haftalık ders sayısı 0'dan büyük olmalıdır" });
            }

            if (dto.HourlyRate <= 0)
            {
                return BadRequest(new { message = "Saatlik ücret 0'dan büyük olmalıdır" });
            }

            if (dto.DurationDays <= 0)
            {
                return BadRequest(new { message = "Paket süresi 0'dan büyük olmalıdır" });
            }

            var package = await _packageService.CreatePackageAsync(dto);
            return CreatedAtAction(nameof(GetPackage), new { id = package.Id }, package);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket oluşturma başarısız: {ex.Message}" });
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> GetPackage(int id)
    {
        try
        {
            var package = await _packageService.GetPackageByIdAsync(id);
            if (package == null)
            {
                return NotFound(new { message = "Paket bulunamadı" });
            }

            return Ok(package);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet]
    [Authorize(Roles = "StudioAdmin,Customer")]
    public async Task<IActionResult> GetAllPackages([FromQuery] bool? activeOnly = null)
    {
        try
        {
            var packages = activeOnly == true
                ? await _packageService.GetActivePackagesAsync()
                : await _packageService.GetAllPackagesAsync();

            return Ok(packages);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paketler getirme başarısız: {ex.Message}" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> UpdatePackage(int id, [FromBody] UpdateEducationPackageDto dto)
    {
        try
        {
            if (id != dto.Id)
            {
                return BadRequest(new { message = "ID uyuşmazlığı" });
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Paket adı gereklidir" });
            }

            if (dto.WeeklyLessonCount <= 0)
            {
                return BadRequest(new { message = "Haftalık ders sayısı 0'dan büyük olmalıdır" });
            }

            if (dto.HourlyRate <= 0)
            {
                return BadRequest(new { message = "Saatlik ücret 0'dan büyük olmalıdır" });
            }

            if (dto.DurationDays <= 0)
            {
                return BadRequest(new { message = "Paket süresi 0'dan büyük olmalıdır" });
            }

            var package = await _packageService.UpdatePackageAsync(dto);
            if (package == null)
            {
                return NotFound(new { message = "Paket bulunamadı" });
            }

            return Ok(package);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket güncelleme başarısız: {ex.Message}" });
        }
    }

    [HttpPost("{id}/toggle-status")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> TogglePackageStatus(int id)
    {
        try
        {
            var package = await _packageService.GetPackageByIdAsync(id);
            if (package == null)
            {
                return NotFound(new { message = "Paket bulunamadı" });
            }

            var updateDto = new UpdateEducationPackageDto
            {
                Id = package.Id,
                Name = package.Name,
                WeeklyLessonCount = package.WeeklyLessonCount,
                HourlyRate = package.HourlyRate,
                DurationDays = package.DurationDays,
                IsActive = !package.IsActive
            };

            var updatedPackage = await _packageService.UpdatePackageAsync(updateDto);
            return Ok(new 
            { 
                message = updatedPackage.IsActive ? "Paket aktif edildi" : "Paket pasif edildi",
                package = updatedPackage
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket durumu değiştirilemedi: {ex.Message}" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> DeletePackage(int id)
    {
        try
        {
            var result = await _packageService.DeletePackageAsync(id);
            if (!result)
            {
                return BadRequest(new { message = "Paket silinemedi. Aktif müşteri atamaları olabilir." });
            }

            return Ok(new { message = "Paket başarıyla silindi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket silme başarısız: {ex.Message}" });
        }
    }

    // Package Assignment Endpoints

    [HttpPost("assign")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> AssignPackageToCustomer([FromBody] AssignPackageToCustomerDto dto)
    {
        try
        {
            if (dto.CustomerId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir müşteri ID'si gereklidir" });
            }

            if (dto.EducationPackageId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir paket ID'si gereklidir" });
            }

            if (dto.StartDate == default)
            {
                return BadRequest(new { message = "Başlangıç tarihi gereklidir" });
            }

            var customerPackage = await _packageService.AssignPackageToCustomerAsync(dto);
            return Ok(new
            {
                message = "Paket başarıyla atandı",
                customerPackage = customerPackage
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket atama başarısız: {ex.Message}" });
        }
    }

    [HttpGet("customer/{customerId}/active")]
    [Authorize(Roles = "StudioAdmin,Trainer,Customer")]
    public async Task<IActionResult> GetActiveCustomerPackage(int customerId)
    {
        try
        {
            if (customerId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir müşteri ID'si gereklidir" });
            }

            var customerPackage = await _packageService.GetActiveCustomerPackageAsync(customerId);
            if (customerPackage == null)
            {
                return NotFound(new { message = "Aktif paket bulunamadı" });
            }

            return Ok(customerPackage);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Aktif paket getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("customer/{customerId}/history")]
    [Authorize(Roles = "StudioAdmin,Trainer,Customer")]
    public async Task<IActionResult> GetCustomerPackageHistory(int customerId)
    {
        try
        {
            if (customerId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir müşteri ID'si gereklidir" });
            }

            var packages = await _packageService.GetCustomerPackageHistoryAsync(customerId);
            return Ok(packages);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket geçmişi getirme başarısız: {ex.Message}" });
        }
    }

    [HttpPost("customer-package/{customerPackageId}/deactivate")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> DeactivateCustomerPackage(int customerPackageId)
    {
        try
        {
            if (customerPackageId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir müşteri paket ID'si gereklidir" });
            }

            var result = await _packageService.DeactivateCustomerPackageAsync(customerPackageId);
            if (!result)
            {
                return NotFound(new { message = "Müşteri paketi bulunamadı" });
            }

            return Ok(new { message = "Müşteri paketi deaktif edildi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket deaktifleştirme başarısız: {ex.Message}" });
        }
    }

    [HttpPost("customer-package/{customerPackageId}/activate")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> ActivateCustomerPackage(int customerPackageId)
    {
        try
        {
            if (customerPackageId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir müşteri paket ID'si gereklidir" });
            }

            var result = await _packageService.ActivateCustomerPackageAsync(customerPackageId);
            if (!result)
            {
                return NotFound(new { message = "Müşteri paketi bulunamadı" });
            }

            return Ok(new { message = "Müşteri paketi aktif edildi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket aktifleştirme başarısız: {ex.Message}" });
        }
    }

    [HttpDelete("customer-package/{customerPackageId}")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> DeleteCustomerPackage(int customerPackageId)
    {
        try
        {
            if (customerPackageId <= 0)
            {
                return BadRequest(new { message = "Geçerli bir müşteri paket ID'si gereklidir" });
            }

            var result = await _packageService.DeleteCustomerPackageAsync(customerPackageId);
            if (!result)
            {
                return NotFound(new { message = "Müşteri paketi bulunamadı" });
            }

            return Ok(new { message = "Müşteri paketi başarıyla silindi" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paket silme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("my-packages")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyPackages()
    {
        try
        {
            var userId = CurrentUserId;
            if (userId == 0)
            {
                return Unauthorized(new { message = "Kullanıcı bilgisi bulunamadı" });
            }

            // Get customer by userId using CustomerService
            var customer = await _customerService.GetCustomerByUserIdAsync(userId);

            if (customer == null)
            {
                return NotFound(new { message = "Müşteri bilgisi bulunamadı" });
            }

            var packages = await _packageService.GetCustomerPackageHistoryAsync(customer.Id);
            return Ok(packages);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Paketler getirme başarısız: {ex.Message}" });
        }
    }
}
