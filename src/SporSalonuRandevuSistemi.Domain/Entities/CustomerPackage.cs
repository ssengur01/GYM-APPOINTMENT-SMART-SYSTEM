using SporSalonuRandevuSistemi.Domain.Common;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class CustomerPackage : BaseEntity
{
    public int CustomerId { get; set; }
    public int EducationPackageId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
    
    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public EducationPackage EducationPackage { get; set; } = null!;
}
