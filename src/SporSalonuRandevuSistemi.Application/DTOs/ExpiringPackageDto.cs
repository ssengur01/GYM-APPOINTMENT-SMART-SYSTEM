namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Paketi bitmek üzere olan müşteri bilgilerini içeren model
/// </summary>
public class ExpiringPackageDto
{
    /// <summary>
    /// Müşteri paket ID'si
    /// </summary>
    public int CustomerPackageId { get; set; }
    
    /// <summary>
    /// Müşteri ID'si
    /// </summary>
    public int CustomerId { get; set; }
    
    /// <summary>
    /// Müşteri adı
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;
    
    /// <summary>
    /// Müşteri telefon numarası
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Paket ID'si
    /// </summary>
    public int PackageId { get; set; }
    
    /// <summary>
    /// Paket adı
    /// </summary>
    public string PackageName { get; set; } = string.Empty;
    
    /// <summary>
    /// Başlangıç tarihi
    /// </summary>
    public DateTime StartDate { get; set; }
    
    /// <summary>
    /// Bitiş tarihi
    /// </summary>
    public DateTime EndDate { get; set; }
    
    /// <summary>
    /// Kalan gün sayısı
    /// </summary>
    public int DaysRemaining { get; set; }
    
    /// <summary>
    /// Kalan ders sayısı
    /// </summary>
    public int RemainingLessons { get; set; }
    
    /// <summary>
    /// Toplam ders sayısı
    /// </summary>
    public int TotalLessons { get; set; }
}
