namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// DTO for compensation credits grouped by status
/// Requirement 7.3: WHEN yönetici telafi kredisi raporunu görüntüler THEN sistem tüm telafi kredilerini (aktif, kullanılmış, süresi dolmuş) durumlarına göre gruplandırmalıdır
/// </summary>
public class CompensationCreditsGroupedDto
{
    public List<CompensationCreditDto> ActiveCredits { get; set; } = new();
    public List<CompensationCreditDto> UsedCredits { get; set; } = new();
    public List<CompensationCreditDto> ExpiredCredits { get; set; } = new();
}
