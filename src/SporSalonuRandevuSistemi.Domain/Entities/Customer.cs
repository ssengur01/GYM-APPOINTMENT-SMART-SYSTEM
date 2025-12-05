using SporSalonuRandevuSistemi.Domain.Common;
using SporSalonuRandevuSistemi.Domain.Enums;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class Customer : BaseEntity
{
    public int? UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public CustomerLevel Level { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation properties
    public User? User { get; set; }
    public ICollection<CustomerPackage> Packages { get; set; } = new List<CustomerPackage>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<CompensationCredit> CompensationCredits { get; set; } = new List<CompensationCredit>();
    public ICollection<EmailReminder> EmailReminders { get; set; } = new List<EmailReminder>();
}
