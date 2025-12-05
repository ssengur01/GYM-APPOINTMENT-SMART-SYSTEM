namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// DTO for compensation credit statistics
/// Requirement 7.4: WHEN telafi raporu görüntülenir THEN sistem toplam telafi kredisi istatistiklerini (oluşturulan, kullanılan, süresi dolan) göstermelidir
/// </summary>
public class CompensationStatisticsDto
{
    public int TotalCreated { get; set; }
    public int TotalUsed { get; set; }
    public int TotalExpired { get; set; }
    public int TotalActive { get; set; }
    
    public int TotalCreatedHours { get; set; }
    public int TotalUsedHours { get; set; }
    public int TotalExpiredHours { get; set; }
    public int TotalActiveHours { get; set; }
    
    public decimal UsageRate { get; set; }
    public decimal ExpirationRate { get; set; }
}
