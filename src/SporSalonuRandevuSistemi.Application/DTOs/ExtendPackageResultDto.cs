namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// Paket uzatma sonucu bilgilerini içeren model
/// </summary>
public class ExtendPackageResultDto
{
    /// <summary>
    /// Yeni bitiş tarihi
    /// </summary>
    public DateTime NewEndDate { get; set; }
    
    /// <summary>
    /// Kaç gün uzatıldığı
    /// </summary>
    public int ExtensionDays { get; set; }
    
    /// <summary>
    /// Seçilen paket adı
    /// </summary>
    public string PackageName { get; set; } = string.Empty;
}
