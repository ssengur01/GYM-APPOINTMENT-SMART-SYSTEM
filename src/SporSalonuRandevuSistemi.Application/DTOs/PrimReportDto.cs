namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// DTO for prim (bonus) report details.
/// Requirements 19.1, 19.2: Contains all required details for prim reporting
/// Requirement 8.3: Show official holiday work days separately
/// </summary>
public class PrimReportDto
{
    public int BonusId { get; set; }
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public DateTime DersTarihi { get; set; }
    public string DersTipi { get; set; } = string.Empty; // "Normal", "Fazla Mesai", or "Resmi Tatil"
    public bool IsOfficialHolidayWork { get; set; } // Resmi tatilde çalışma mı?
    public string PaketBilgisi { get; set; } = string.Empty;
    public decimal HesaplananPrimTutari { get; set; }
    public bool OdemeDurumu { get; set; }
    public DateTime? OdemeTarihi { get; set; }
    public string MusteriAdi { get; set; } = string.Empty;
    public int AppointmentId { get; set; }
}
