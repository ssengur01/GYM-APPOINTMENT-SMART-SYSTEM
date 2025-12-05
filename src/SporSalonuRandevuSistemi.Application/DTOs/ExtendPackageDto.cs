using System.ComponentModel.DataAnnotations;

namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Paket uzatma için kullanılan model
/// </summary>
public class ExtendPackageDto
{
    /// <summary>
    /// Uzatma için seçilen eğitim paketi ID'si
    /// </summary>
    /// <example>2</example>
    [Required(ErrorMessage = "Eğitim paketi seçilmelidir")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir paket seçiniz")]
    public int EducationPackageId { get; set; }
}
