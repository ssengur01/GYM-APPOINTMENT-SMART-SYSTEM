namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Represents room availability information for a specific time slot.
/// Requirements: 5.2, 5.3
/// </summary>
public class RoomAvailabilityDto
{
    public int RoomId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public int TotalCapacity { get; set; }
    public int OccupiedCount { get; set; }
    public int AvailableCount { get; set; }
    public DateTime DateTime { get; set; }
    public AvailabilityStatus Status { get; set; }
}

public enum AvailabilityStatus
{
    Available,    // Yeşil: Boş
    AlmostFull,   // Sarı: Dolmak üzere
    Full          // Kırmızı: Dolu
}
