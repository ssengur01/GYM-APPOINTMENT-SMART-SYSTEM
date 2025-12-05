using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Application.DTOs;

public class AppointmentDto
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int CustomerId { get; set; }
    public int TrainerId { get; set; }
    public int RoomId { get; set; }
    public DateTime DateTime { get; set; }
    public int DurationMinutes { get; set; }
    public AppointmentStatus Status { get; set; }
    public bool IsCompensation { get; set; }
    public int? CompensationCreditId { get; set; }
    public bool IsHolidayWork { get; set; }
    public bool IsOfficialHolidayAppointment { get; set; }
    public bool AttendanceConfirmed { get; set; }
    public DateTime? AttendanceConfirmedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties for display
    public string? CustomerName { get; set; }
    public string? TrainerName { get; set; }
    public string? RoomName { get; set; }
}
