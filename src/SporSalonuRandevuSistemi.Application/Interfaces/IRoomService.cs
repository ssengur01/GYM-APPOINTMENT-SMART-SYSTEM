using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IRoomService
{
    Task<RoomDto> CreateRoomAsync(CreateRoomDto dto);
    Task<RoomDto> GetRoomByIdAsync(int id);
    Task<List<RoomDto>> GetAllRoomsAsync();
    Task<List<RoomDto>> GetActiveRoomsAsync();
    Task<RoomDto> UpdateRoomAsync(UpdateRoomDto dto);
    Task<bool> DeleteRoomAsync(int id);
}
