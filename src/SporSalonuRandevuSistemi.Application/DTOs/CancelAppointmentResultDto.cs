namespace SporSalonuRandevuSistemi.Application.DTOs;

public class CancelAppointmentResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public CompensationCreditDto? CompensationCredit { get; set; }
}
