namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Vardiya ataması bilgilerini içeren model
/// </summary>
public class ShiftAssignmentDto
{
    /// <summary>
    /// Atama ID'si
    /// </summary>
    /// <example>101</example>
    public int Id { get; set; }
    
    /// <summary>
    /// Tenant ID'si
    /// </summary>
    /// <example>1</example>
    public int TenantId { get; set; }
    
    /// <summary>
    /// Eğitmen ID'si
    /// </summary>
    /// <example>5</example>
    public int TrainerId { get; set; }
    
    /// <summary>
    /// Vardiya tanım ID'si
    /// </summary>
    /// <example>1</example>
    public int ShiftDefinitionId { get; set; }
    
    /// <summary>
    /// Atama tarihi
    /// </summary>
    /// <example>2024-12-15T00:00:00</example>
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
    
    /// <summary>
    /// Vardiya adı (örn: Sabahçı, Öğlenci, Akşamcı)
    /// </summary>
    /// <example>Sabahçı</example>
    public string ShiftName { get; set; } = string.Empty;
    
    /// <summary>
    /// Vardiya başlangıç saati
    /// </summary>
    /// <example>08:00:00</example>
    public TimeSpan StartTime { get; set; }
    
    /// <summary>
    /// Vardiya bitiş saati
    /// </summary>
    /// <example>16:00:00</example>
    public TimeSpan EndTime { get; set; }
}
