using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

/// <summary>
/// Service for calculating room and trainer availability.
/// Requirements: 5.2, 5.3, 14.3
/// </summary>
public interface IAvailabilityService
{
    /// <summary>
    /// Gets room availability for a specific date and time.
    /// Requirement 5.2: Check current occupancy and prevent creation if capacity is reached
    /// Requirement 5.3: Show dolu (occupied), boş (available), and toplam kapasite (total capacity) counts
    /// </summary>
    Task<RoomAvailabilityDto> GetRoomAvailabilityAsync(int roomId, DateTime dateTime);
    
    /// <summary>
    /// Gets availability for all rooms at a specific date and time.
    /// </summary>
    Task<IEnumerable<RoomAvailabilityDto>> GetAllRoomsAvailabilityAsync(DateTime dateTime);
    
    /// <summary>
    /// Gets trainer availability for a specific date and time.
    /// Requirement 14.3: Show each trainer's current occupancy count and availability status
    /// </summary>
    Task<TrainerAvailabilityDto> GetTrainerAvailabilityAsync(int trainerId, DateTime dateTime);
    
    /// <summary>
    /// Gets availability for all trainers at a specific date and time.
    /// </summary>
    Task<IEnumerable<TrainerAvailabilityDto>> GetAllTrainersAvailabilityAsync(DateTime dateTime);
    
    /// <summary>
    /// Gets the occupancy count for a room at a specific time.
    /// </summary>
    Task<int> GetRoomOccupancyCountAsync(int roomId, DateTime dateTime);
    
    /// <summary>
    /// Gets the occupancy count for a trainer at a specific time.
    /// </summary>
    Task<int> GetTrainerOccupancyCountAsync(int trainerId, DateTime dateTime);
}
