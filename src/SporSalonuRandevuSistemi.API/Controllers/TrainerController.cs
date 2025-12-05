using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TrainerController : BaseController
{
    private readonly ITrainerService _trainerService;

    public TrainerController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    [HttpPost]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> CreateTrainer([FromBody] CreateTrainerDto dto)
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

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { message = "Şifre gereklidir" });
            }

            var trainer = await _trainerService.CreateTrainerAsync(dto);
            return CreatedAtAction(nameof(GetTrainer), new { id = trainer.Id }, trainer);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Eğitmen oluşturma başarısız: {ex.Message}" });
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> GetTrainer(int id)
    {
        try
        {
            var trainer = await _trainerService.GetTrainerByIdAsync(id);
            if (trainer == null)
            {
                return NotFound(new { message = "Eğitmen bulunamadı" });
            }

            return Ok(trainer);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Eğitmen getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> GetAllTrainers([FromQuery] bool? activeOnly = null)
    {
        try
        {
            var trainers = activeOnly == true
                ? await _trainerService.GetActiveTrainersAsync()
                : await _trainerService.GetAllTrainersAsync();

            return Ok(trainers);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Eğitmenler getirme başarısız: {ex.Message}" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> UpdateTrainer(int id, [FromBody] UpdateTrainerDto dto)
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

            var trainer = await _trainerService.UpdateTrainerAsync(dto);
            if (trainer == null)
            {
                return NotFound(new { message = "Eğitmen bulunamadı" });
            }

            return Ok(trainer);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Eğitmen güncelleme başarısız: {ex.Message}" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "StudioAdmin")]
    public async Task<IActionResult> DeleteTrainer(int id)
    {
        try
        {
            var result = await _trainerService.DeleteTrainerAsync(id);
            if (!result)
            {
                return BadRequest(new { message = "Eğitmen silinemedi. Aktif randevuları olabilir." });
            }

            return Ok(new { message = "Eğitmen başarıyla silindi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Eğitmen silme başarısız: {ex.Message}" });
        }
    }

    [HttpGet("me")]
    [Authorize(Roles = "Trainer")]
    public async Task<IActionResult> GetMyInfo()
    {
        try
        {
            var userId = CurrentUserId;
            if (userId == 0)
            {
                return Unauthorized(new { message = "Kullanıcı bilgisi bulunamadı" });
            }

            // Get trainer by userId using optimized method
            var trainer = await _trainerService.GetTrainerByUserIdAsync(userId);

            if (trainer == null)
            {
                return NotFound(new { message = "Eğitmen bilgisi bulunamadı" });
            }

            return Ok(trainer);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Eğitmen bilgisi getirme başarısız: {ex.Message}" });
        }
    }
}
