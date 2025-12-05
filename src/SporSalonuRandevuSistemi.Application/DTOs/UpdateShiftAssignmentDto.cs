using System.ComponentModel.DataAnnotations;

namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Vardiya atamasını güncellemek için kullanılan model
/// </summary>
public class UpdateShiftAssignmentDto
{
    /// <summary>
    /// Vardiya tanım ID'si
    /// </summary>
    /// <example>2</example>
    [Required(ErrorMessage = "Vardiya tanım ID gereklidir")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir vardiya tanım ID'si giriniz")]
    public int ShiftDefinitionId { get; set; }
    
    /// <summary>
    /// Atama tarihi (opsiyonel - değiştirilmek istenirse)
    /// </summary>
    /// <example>2024-12-16T00:00:00</example>
    public DateTime? Date { get; set; }
    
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
