using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;

namespace SporSalonuRandevuSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "StudioAdmin")]
public class RoomController : BaseController
{
    private readonly IRoomService _roomService;

    public RoomController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Salon adı gereklidir" });
            }

            if (dto.Capacity <= 0)
            {
                return BadRequest(new { message = "Kapasite 0'dan büyük olmalıdır" });
            }

            var room = await _roomService.CreateRoomAsync(dto);
            return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Salon oluşturma başarısız: {ex.Message}" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoom(int id)
    {
        try
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            if (room == null)
            {
                return NotFound(new { message = "Salon bulunamadı" });
            }

            return Ok(room);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Salon getirme başarısız: {ex.Message}" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAllRooms([FromQuery] bool? activeOnly = null)
    {
        try
        {
            var rooms = activeOnly == true
                ? await _roomService.GetActiveRoomsAsync()
                : await _roomService.GetAllRoomsAsync();

            return Ok(rooms);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Salonlar getirme başarısız: {ex.Message}" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoom(int id, [FromBody] UpdateRoomDto dto)
    {
        try
        {
            if (id != dto.Id)
            {
                return BadRequest(new { message = "ID uyuşmazlığı" });
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Salon adı gereklidir" });
            }

            if (dto.Capacity <= 0)
            {
                return BadRequest(new { message = "Kapasite 0'dan büyük olmalıdır" });
            }

            var room = await _roomService.UpdateRoomAsync(dto);
            if (room == null)
            {
                return NotFound(new { message = "Salon bulunamadı" });
            }

            return Ok(room);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Salon güncelleme başarısız: {ex.Message}" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        try
        {
            var result = await _roomService.DeleteRoomAsync(id);
            if (!result)
            {
                return BadRequest(new { message = "Salon silinemedi. Aktif randevuları olabilir." });
            }

            return Ok(new { message = "Salon başarıyla silindi" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = $"Salon silme başarısız: {ex.Message}" });
        }
    }
}
