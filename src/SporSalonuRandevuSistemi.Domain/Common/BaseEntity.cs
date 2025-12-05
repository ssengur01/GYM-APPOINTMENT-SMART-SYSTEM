namespace SporSalonuRandevuSistemi.Domain.Common;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public int TenantId { get; set; }
}
