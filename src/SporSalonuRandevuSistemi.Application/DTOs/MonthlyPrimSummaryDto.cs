namespace SporSalonuRandevuSistemi.Application.DTOs;

/// <summary>
/// DTO for monthly prim aggregation summary.
/// Requirement 19.3: Monthly prim aggregation for each eğitmen
/// Requirement 8.3: Show official holiday work days separately
/// </summary>
public class MonthlyPrimSummaryDto
{
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }
    public int TotalDersler { get; set; }
    public int NormalDersler { get; set; }
    public int FazlaMesaiDersler { get; set; }
    public int ResmiTatilDersler { get; set; } // Resmi tatilde verilen dersler
    public decimal TotalPrimAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal UnpaidAmount { get; set; }
    public List<PrimReportDto> Details { get; set; } = new();
}
