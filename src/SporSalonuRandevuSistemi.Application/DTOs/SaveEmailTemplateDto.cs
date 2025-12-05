using System.ComponentModel.DataAnnotations;

namespace SporSalonuRandevuSistemi.Application.DTOs;

public class SaveEmailTemplateDto
{
    [Required(ErrorMessage = "Konu gereklidir")]
    public string Subject { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Şablon içeriği gereklidir")]
    public string BodyTemplate { get; set; } = string.Empty;
}
