using SporSalonuRandevuSistemi.Domain.Common;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class Trainer : BaseEntity
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<ShiftAssignment> ShiftAssignments { get; set; } = new List<ShiftAssignment>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Bonus> Bonuses { get; set; } = new List<Bonus>();
}
