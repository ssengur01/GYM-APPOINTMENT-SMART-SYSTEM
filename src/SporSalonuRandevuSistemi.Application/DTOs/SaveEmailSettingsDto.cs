using System.ComponentModel.DataAnnotations;

namespace SporSalonuRandevuSistemi.Application.DTOs;

public class SaveEmailSettingsDto
{
    [Required(ErrorMessage = "SMTP sunucu adresi gereklidir")]
    public string SmtpHost { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "SMTP port numarası gereklidir")]
    [Range(1, 65535, ErrorMessage = "Port numarası 1-65535 arasında olmalıdır")]
    public int SmtpPort { get; set; }
    
    public bool UseSsl { get; set; } = true;
    
    [Required(ErrorMessage = "Gönderici email adresi gereklidir")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string SenderEmail { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Gönderici adı gereklidir")]
    public string SenderName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Email şifresi gereklidir")]
    public string Password { get; set; } = string.Empty;
}
