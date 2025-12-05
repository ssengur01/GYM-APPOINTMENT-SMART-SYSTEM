namespace SporSalonuRandevuSistemi.Application.DTOs;

public class AssignPackageToCustomerDto
{
    public int CustomerId { get; set; }
    public int EducationPackageId { get; set; }
    public DateTime StartDate { get; set; }
}
