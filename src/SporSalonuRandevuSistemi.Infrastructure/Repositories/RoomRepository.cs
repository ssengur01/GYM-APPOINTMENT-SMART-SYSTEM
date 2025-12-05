using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class RoomRepository : Repository<Room>, IRoomRepository
{
    public RoomRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Room>> GetActiveRoomsAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(r => r.IsActive)
            .ToListAsync();
    }

    public async Task<int> GetOccupancyCountAsync(int roomId, DateTime dateTime)
    {
        // Check occupancy for the same date, hour, and minute (not exact DateTime)
        // This allows multiple trainers to have appointments at the same time slot
        return await _context.Appointments
            .AsNoTracking()
            .CountAsync(a => a.RoomId == roomId && 
                           a.DateTime.Date == dateTime.Date &&
                           a.DateTime.Hour == dateTime.Hour &&
                           a.DateTime.Minute == dateTime.Minute &&
                           a.Status == AppointmentStatus.Scheduled);
    }

    public async Task<bool> IsCapacityAvailableAsync(int roomId, DateTime dateTime)
    {
        var room = await _dbSet.FindAsync(roomId);
        if (room == null) return false;

        var occupancy = await GetOccupancyCountAsync(roomId, dateTime);
        return occupancy < room.Capacity;
    }
}
