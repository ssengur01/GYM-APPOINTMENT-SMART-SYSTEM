using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface IRoomRepository : IRepository<Room>
{
    Task<IEnumerable<Room>> GetActiveRoomsAsync();
    Task<int> GetOccupancyCountAsync(int roomId, DateTime dateTime);
    Task<bool> IsCapacityAvailableAsync(int roomId, DateTime dateTime);
}
