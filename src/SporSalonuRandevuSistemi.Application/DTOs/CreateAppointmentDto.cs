namespace SporSalonuRandevuSistemi.Application.DTOs;

public class CreateAppointmentDto
{
    public int CustomerId { get; set; }
    public int TrainerId { get; set; }
    public int RoomId { get; set; }
    public DateTime DateTime { get; set; }
    public int DurationMinutes { get; set; } = 60; // Default 60 minutes
}
