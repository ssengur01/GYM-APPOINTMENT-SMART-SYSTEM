using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface IEmailTemplateService
{
    Task<EmailTemplateDto?> GetTemplateAsync();
    Task<EmailTemplateDto> SaveTemplateAsync(SaveEmailTemplateDto dto);
    Task<string> RenderTemplateAsync(int appointmentId);
}
