using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Application.DTOs;

public class CreateCustomerDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public CustomerLevel Level { get; set; }
    public string? Password { get; set; } // Optional - customer may not have login access
}
