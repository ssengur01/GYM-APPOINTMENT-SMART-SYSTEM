using System.ComponentModel.DataAnnotations;

namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Aylık vardiya ataması için istek modeli
/// </summary>
public class AssignMonthlyShiftsDto
{
    /// <summary>
    /// Vardiya atanacak eğitmenin ID'si
    /// </summary>
    /// <example>5</example>
    [Required(ErrorMessage = "Eğitmen ID gereklidir")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir eğitmen ID giriniz")]
    public int TrainerId { get; set; }
    
    /// <summary>
    /// Atama yapılacak yıl (2020-2100 arası)
    /// </summary>
    /// <example>2024</example>
    [Required(ErrorMessage = "Yıl gereklidir")]
    [Range(2020, 2100, ErrorMessage = "Geçerli bir yıl giriniz")]
    public int Year { get; set; }
    
    /// <summary>
    /// Atama yapılacak ay (1-12 arası)
    /// </summary>
    /// <example>12</example>
    [Required(ErrorMessage = "Ay gereklidir")]
    [Range(1, 12, ErrorMessage = "Ay 1-12 arasında olmalıdır")]
    public int Month { get; set; }
    
    /// <summary>
    /// Otomatik rotasyon kullanılıp kullanılmayacağı. 
    /// true ise haftalık olarak vardiyalar döngüsel şekilde atanır.
    /// </summary>
    /// <example>true</example>
    public bool UseRotation { get; set; }
    
    /// <summary>
    /// Rotasyon başlangıç vardiyası ID'si. 
    /// UseRotation=true ise zorunludur.
    /// </summary>
    /// <example>1</example>
    [RequiredIfRotation]
    public int? StartingShiftId { get; set; }
}
