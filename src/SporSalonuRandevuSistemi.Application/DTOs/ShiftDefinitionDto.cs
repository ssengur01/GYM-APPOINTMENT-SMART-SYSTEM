namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Vardiya tanımı bilgilerini içeren model
/// </summary>
public class ShiftDefinitionDto
{
    /// <summary>
    /// Vardiya tanım ID'si
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }
    
    /// <summary>
    /// Tenant ID'si
    /// </summary>
    /// <example>1</example>
    public int TenantId { get; set; }
    
    /// <summary>
    /// Vardiya adı (örn: Sabahçı, Öğlenci, Akşamcı)
    /// </summary>
    /// <example>Sabahçı</example>
    public string Name { get; set; } = string.Empty;
    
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
