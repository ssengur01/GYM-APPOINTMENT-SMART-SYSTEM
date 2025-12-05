using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

/// <summary>
/// Service for calculating room and trainer availability.
/// Requirements: 5.2, 5.3, 14.3
/// </summary>
public class AvailabilityService : IAvailabilityService
{
    private readonly ApplicationDbContext _context;
    private readonly IRoomRepository _roomRepository;
    private readonly ITrainerRepository _trainerRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IShiftRepository _shiftRepository;

    public AvailabilityService(
        ApplicationDbContext context,
        IRoomRepository roomRepository,
        ITrainerRepository trainerRepository,
        IAppointmentRepository appointmentRepository,
        IShiftRepository shiftRepository)
    {
        _context = context;
        _roomRepository = roomRepository;
        _trainerRepository = trainerRepository;
        _appointmentRepository = appointmentRepository;
        _shiftRepository = shiftRepository;
    }

    /// <summary>
    /// Gets room availability for a specific date and time.
    /// Requirement 5.2: Check current occupancy and prevent creation if capacity is reached
    /// Requirement 5.3: Show dolu (occupied), boş (available), and toplam kapasite (total capacity) counts
    /// </summary>
    public async Task<RoomAvailabilityDto> GetRoomAvailabilityAsync(int roomId, DateTime dateTime)
    {
        var room = await _roomRepository.GetByIdAsync(roomId);
        if (room == null)
        {
            throw new InvalidOperationException($"Salon bulunamadı: {roomId}");
        }

        var occupancyCount = await GetRoomOccupancyCountAsync(roomId, dateTime);
        var availableCount = room.Capacity - occupancyCount;

        return new RoomAvailabilityDto
        {
            RoomId = room.Id,
            RoomName = room.Name,
            TotalCapacity = room.Capacity,
            OccupiedCount = occupancyCount,
            AvailableCount = availableCount,
            DateTime = dateTime,
            Status = DetermineAvailabilityStatus(occupancyCount, room.Capacity)
        };
    }

    /// <summary>
    /// Gets availability for all rooms at a specific date and time.
    /// </summary>
    public async Task<IEnumerable<RoomAvailabilityDto>> GetAllRoomsAvailabilityAsync(DateTime dateTime)
    {
        var rooms = await _roomRepository.GetActiveRoomsAsync();
        var availabilities = new List<RoomAvailabilityDto>();

        foreach (var room in rooms)
        {
            var availability = await GetRoomAvailabilityAsync(room.Id, dateTime);
            availabilities.Add(availability);
        }

        return availabilities;
    }

    /// <summary>
    /// Gets trainer availability for a specific date and time.
    /// Requirement 14.3: Show each trainer's current occupancy count and availability status
    /// </summary>
    public async Task<TrainerAvailabilityDto> GetTrainerAvailabilityAsync(int trainerId, DateTime dateTime)
    {
        var trainer = await _trainerRepository.GetByIdAsync(trainerId);
        if (trainer == null)
        {
            throw new InvalidOperationException($"Eğitmen bulunamadı: {trainerId}");
        }

        var shiftAssignment = await _shiftRepository.GetTrainerShiftForDateAsync(trainerId, dateTime.Date);
        var occupancyCount = await GetTrainerOccupancyCountAsync(trainerId, dateTime);

        bool hasShift = shiftAssignment != null;
        bool isAvailable = hasShift; // Trainer is available if they have a shift assignment

        return new TrainerAvailabilityDto
        {
            TrainerId = trainer.Id,
            TrainerName = $"{trainer.FirstName} {trainer.LastName}",
            IsAvailable = isAvailable,
            HasShiftAssignment = hasShift,
            CurrentOccupancyCount = occupancyCount,
            DateTime = dateTime,
            ShiftName = shiftAssignment?.ShiftDefinition?.Name
        };
    }

    /// <summary>
    /// Gets availability for all trainers at a specific date and time.
    /// </summary>
    public async Task<IEnumerable<TrainerAvailabilityDto>> GetAllTrainersAvailabilityAsync(DateTime dateTime)
    {
        var trainers = await _trainerRepository.GetActiveTrainersAsync();
        var availabilities = new List<TrainerAvailabilityDto>();

        foreach (var trainer in trainers)
        {
            var availability = await GetTrainerAvailabilityAsync(trainer.Id, dateTime);
            availabilities.Add(availability);
        }

        return availabilities;
    }

    /// <summary>
    /// Gets the occupancy count for a room at a specific time.
    /// Counts scheduled appointments for the room at the given date/time.
    /// </summary>
    public async Task<int> GetRoomOccupancyCountAsync(int roomId, DateTime dateTime)
    {
        // Count appointments that overlap with the given time
        // For simplicity, we'll count appointments on the same hour
        var startOfHour = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0);
        var endOfHour = startOfHour.AddHours(1);

        return await _context.Appointments
            .Where(a => a.RoomId == roomId &&
                       a.DateTime >= startOfHour &&
                       a.DateTime < endOfHour &&
                       a.Status == AppointmentStatus.Scheduled)
            .CountAsync();
    }

    /// <summary>
    /// Gets the occupancy count for a trainer at a specific time.
    /// Counts scheduled appointments for the trainer at the given date/time.
    /// </summary>
    public async Task<int> GetTrainerOccupancyCountAsync(int trainerId, DateTime dateTime)
    {
        // Count appointments that overlap with the given time
        var startOfHour = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0);
        var endOfHour = startOfHour.AddHours(1);

        return await _context.Appointments
            .Where(a => a.TrainerId == trainerId &&
                       a.DateTime >= startOfHour &&
                       a.DateTime < endOfHour &&
                       a.Status == AppointmentStatus.Scheduled)
            .CountAsync();
    }

    /// <summary>
    /// Determines the availability status based on occupancy and capacity.
    /// Yeşil (Available): Less than 70% full
    /// Sarı (AlmostFull): 70-99% full
    /// Kırmızı (Full): 100% full
    /// </summary>
    private AvailabilityStatus DetermineAvailabilityStatus(int occupancy, int capacity)
    {
        if (capacity == 0)
        {
            return AvailabilityStatus.Full;
        }

        var occupancyPercentage = (double)occupancy / capacity;

        if (occupancyPercentage >= 1.0)
        {
            return AvailabilityStatus.Full; // Kırmızı: Dolu
        }
        else if (occupancyPercentage >= 0.7)
        {
            return AvailabilityStatus.AlmostFull; // Sarı: Dolmak üzere
        }
        else
        {
            return AvailabilityStatus.Available; // Yeşil: Boş
        }
    }
}
