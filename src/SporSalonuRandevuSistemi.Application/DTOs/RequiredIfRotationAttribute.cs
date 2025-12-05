using System.ComponentModel.DataAnnotations;

namespace SporSalonuRandevuSistemi.Application.DTOs;

public class RequiredIfRotationAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var instance = validationContext.ObjectInstance as AssignMonthlyShiftsDto;
        
        if (instance == null)
        {
            return ValidationResult.Success;
        }
        
        if (instance.UseRotation && (value == null || (int?)value == null))
        {
            return new ValidationResult("Rotasyon için başlangıç vardiyası seçilmelidir");
        }
        
        return ValidationResult.Success;
    }
}
