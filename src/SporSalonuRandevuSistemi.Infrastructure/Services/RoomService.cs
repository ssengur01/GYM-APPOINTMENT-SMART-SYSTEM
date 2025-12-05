using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class RoomService : IRoomService
{
    private readonly ApplicationDbContext _context;
    private readonly IRoomRepository _roomRepository;
    private readonly ITenantService _tenantService;
    private readonly ICacheService _cacheService;
    private const string AllRoomsCacheKey = "rooms-all";

    public RoomService(
        ApplicationDbContext context,
        IRoomRepository roomRepository,
        ITenantService tenantService,
        ICacheService cacheService)
    {
        _context = context;
        _roomRepository = roomRepository;
        _tenantService = tenantService;
        _cacheService = cacheService;
    }

    public async Task<RoomDto> CreateRoomAsync(CreateRoomDto dto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Salon adı gereklidir", nameof(dto.Name));

        if (dto.Capacity <= 0)
            throw new ArgumentException("Kapasite 0'dan büyük olmalıdır", nameof(dto.Capacity));

        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");

        // Create room
        var room = new Room
        {
            TenantId = tenantId,
            Name = dto.Name,
            Capacity = dto.Capacity,
            IsActive = true
        };

        await _roomRepository.AddAsync(room);
        await _context.SaveChangesAsync();

        // Invalidate cache after creating a new room
        _cacheService.Remove(AllRoomsCacheKey);

        return new RoomDto
        {
            Id = room.Id,
            TenantId = room.TenantId,
            Name = room.Name,
            Capacity = room.Capacity,
            IsActive = room.IsActive
        };
    }

    public async Task<RoomDto> GetRoomByIdAsync(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);

        if (room == null)
            throw new KeyNotFoundException($"Salon bulunamadı: {id}");

        return new RoomDto
        {
            Id = room.Id,
            TenantId = room.TenantId,
            Name = room.Name,
            Capacity = room.Capacity,
            IsActive = room.IsActive
        };
    }

    public async Task<List<RoomDto>> GetAllRoomsAsync()
    {
        // Cache all rooms for 10 minutes
        var rooms = await _cacheService.GetOrSetAsync(
            AllRoomsCacheKey,
            async () =>
            {
                var allRooms = await _context.Rooms.ToListAsync();
                return allRooms.Select(r => new RoomDto
                {
                    Id = r.Id,
                    TenantId = r.TenantId,
                    Name = r.Name,
                    Capacity = r.Capacity,
                    IsActive = r.IsActive
                }).ToList();
            },
            TimeSpan.FromMinutes(10));

        return rooms ?? new List<RoomDto>();
    }

    public async Task<List<RoomDto>> GetActiveRoomsAsync()
    {
        var rooms = await _roomRepository.GetActiveRoomsAsync();

        return rooms.Select(r => new RoomDto
        {
            Id = r.Id,
            TenantId = r.TenantId,
            Name = r.Name,
            Capacity = r.Capacity,
            IsActive = r.IsActive
        }).ToList();
    }

    public async Task<RoomDto> UpdateRoomAsync(UpdateRoomDto dto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Salon adı gereklidir", nameof(dto.Name));

        if (dto.Capacity <= 0)
            throw new ArgumentException("Kapasite 0'dan büyük olmalıdır", nameof(dto.Capacity));

        var room = await _roomRepository.GetByIdAsync(dto.Id);

        if (room == null)
            throw new KeyNotFoundException($"Salon bulunamadı: {dto.Id}");

        // Validate capacity update - new capacity must not be less than current occupancy
        // Get the maximum occupancy for this room across all time slots
        var maxOccupancy = await _context.Appointments
            .Where(a => a.RoomId == dto.Id && a.Status == Domain.Enums.AppointmentStatus.Scheduled)
            .GroupBy(a => a.DateTime)
            .Select(g => g.Count())
            .OrderByDescending(count => count)
            .FirstOrDefaultAsync();

        if (dto.Capacity < maxOccupancy)
            throw new InvalidOperationException(
                $"Yeni kapasite mevcut doluluktan ({maxOccupancy}) az olamaz");

        // Update room information
        room.Name = dto.Name;
        room.Capacity = dto.Capacity;
        room.IsActive = dto.IsActive;

        await _roomRepository.UpdateAsync(room);
        await _context.SaveChangesAsync();

        // Invalidate cache after updating a room
        _cacheService.Remove(AllRoomsCacheKey);

        return new RoomDto
        {
            Id = room.Id,
            TenantId = room.TenantId,
            Name = room.Name,
            Capacity = room.Capacity,
            IsActive = room.IsActive
        };
    }

    public async Task<bool> DeleteRoomAsync(int id)
    {
        var room = await _roomRepository.GetByIdAsync(id);

        if (room == null)
            throw new KeyNotFoundException($"Salon bulunamadı: {id}");

        // Check for scheduled appointments
        var hasScheduledAppointments = await _context.Appointments
            .AnyAsync(a => a.RoomId == id && a.Status == Domain.Enums.AppointmentStatus.Scheduled);

        if (hasScheduledAppointments)
            throw new InvalidOperationException("Planlanmış randevuları olan salon silinemez");

        // Hard delete - remove from database
        await _roomRepository.DeleteAsync(room);
        await _context.SaveChangesAsync();

        // Invalidate cache after deleting a room
        _cacheService.Remove(AllRoomsCacheKey);

        return true;
    }
}
