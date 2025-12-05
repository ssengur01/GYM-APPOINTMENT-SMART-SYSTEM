using SporSalonuRandevuSistemi.Domain.Common;

namespace SporSalonuRandevuSistemi.Domain.Entities;

public class Holiday : BaseEntity
{
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsOfficial { get; set; } = false; // Resmi tatil mi? (bayram, milli bayram)
}
