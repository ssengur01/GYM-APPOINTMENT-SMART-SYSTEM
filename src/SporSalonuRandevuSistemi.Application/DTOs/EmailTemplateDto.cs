namespace SporSalonuRandevuSistemi.Application.DTOs;

public class EmailTemplateDto
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}
