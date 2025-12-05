using SporSalonuRandevuSistemi.Domain.Common;
using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation property
    public Tenant? Tenant { get; set; }
}
