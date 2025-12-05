using System.ComponentModel.DataAnnotations;

namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Manuel vardiya ataması oluşturmak için kullanılan model
/// </summary>
public class CreateShiftAssignmentDto
{
    /// <summary>
    /// Eğitmen ID'si
    /// </summary>
    /// <example>5</example>
    [Required(ErrorMessage = "Eğitmen ID gereklidir")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir eğitmen ID'si giriniz")]
    public int TrainerId { get; set; }
    
    /// <summary>
    /// Vardiya tanım ID'si
    /// </summary>
    /// <example>1</example>
    [Required(ErrorMessage = "Vardiya tanım ID gereklidir")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir vardiya tanım ID'si giriniz")]
    public int ShiftDefinitionId { get; set; }
    
    /// <summary>
    /// Atama tarihi
    /// </summary>
    /// <example>2024-12-15T00:00:00</example>
    [Required(ErrorMessage = "Tarih gereklidir")]
    public DateTime Date { get; set; }
    
    /// <summary>
    /// Tatil günü olup olmadığı
    /// </summary>
    /// <example>false</example>
    public bool IsHoliday { get; set; }
    
    /// <summary>
    /// Fazla mesai olup olmadığı
    /// </summary>
    /// <example>false</example>
    public bool IsOvertimeWork { get; set; }
}
