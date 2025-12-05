using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;
using System.Globalization;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class EmailTemplateService : IEmailTemplateService
{
    private readonly IEmailTemplateRepository _templateRepository;
    private readonly ApplicationDbContext _context;
    private readonly ITenantService _tenantService;

    public EmailTemplateService(
        IEmailTemplateRepository templateRepository,
        ApplicationDbContext context,
        ITenantService tenantService)
    {
        _templateRepository = templateRepository;
        _context = context;
        _tenantService = tenantService;
    }

    public async Task<EmailTemplateDto?> GetTemplateAsync()
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        var template = await _templateRepository.GetByTenantIdAsync(tenantId);
        
        if (template == null)
        {
            return null;
        }

        return new EmailTemplateDto
        {
            Id = template.Id,
            Subject = template.Subject,
            BodyTemplate = template.BodyTemplate,
            IsDefault = template.IsDefault
        };
    }

    public async Task<EmailTemplateDto> SaveTemplateAsync(SaveEmailTemplateDto dto)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        // Check if template already exists for this tenant
        var existingTemplate = await _templateRepository.GetByTenantIdAsync(tenantId);

        EmailTemplate template;
        
        if (existingTemplate != null)
        {
            // Update existing template
            existingTemplate.Subject = dto.Subject;
            existingTemplate.BodyTemplate = dto.BodyTemplate;
            existingTemplate.UpdatedAt = DateTime.UtcNow;
            
            template = await _templateRepository.UpdateAsync(existingTemplate);
        }
        else
        {
            // Create new template
            template = new EmailTemplate
            {
                TenantId = tenantId,
                Subject = dto.Subject,
                BodyTemplate = dto.BodyTemplate,
                IsDefault = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            
            template = await _templateRepository.CreateAsync(template);
        }

        return new EmailTemplateDto
        {
            Id = template.Id,
            Subject = template.Subject,
            BodyTemplate = template.BodyTemplate,
            IsDefault = template.IsDefault
        };
    }

    public async Task<string> RenderTemplateAsync(int appointmentId)
    {
        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        // Get appointment with all related entities
        var appointment = await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Customer)
            .Include(a => a.Trainer)
            .Include(a => a.Room)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
        {
            throw new KeyNotFoundException($"Randevu bulunamadı: {appointmentId}");
        }

        // Get tenant information
        var tenant = await _tenantService.GetCurrentTenantAsync();
        if (tenant == null)
        {
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");
        }

        // Get template (custom or default)
        var customTemplate = await _templateRepository.GetByTenantIdAsync(tenantId);
        var template = customTemplate ?? await _templateRepository.GetDefaultTemplateAsync();

        if (template == null)
        {
            throw new InvalidOperationException("Email şablonu bulunamadı");
        }

        // Render template with placeholders replaced
        var renderedBody = ReplacePlaceholders(
            template.BodyTemplate,
            appointment,
            tenant);

        return renderedBody;
    }

    private string ReplacePlaceholders(
        string template,
        Appointment appointment,
        Tenant tenant)
    {
        var result = template;

        // Customer information
        var customerName = $"{appointment.Customer.FirstName} {appointment.Customer.LastName}";
        result = result.Replace("{{CustomerName}}", customerName, StringComparison.OrdinalIgnoreCase);

        // Appointment date and time (formatted in Turkish locale)
        var appointmentDate = appointment.DateTime.ToString("dd MMMM yyyy dddd, HH:mm", new CultureInfo("tr-TR"));
        result = result.Replace("{{AppointmentDate}}", appointmentDate, StringComparison.OrdinalIgnoreCase);

        // Trainer information
        var trainerName = $"{appointment.Trainer.FirstName} {appointment.Trainer.LastName}";
        result = result.Replace("{{TrainerName}}", trainerName, StringComparison.OrdinalIgnoreCase);

        // Room information
        result = result.Replace("{{RoomName}}", appointment.Room.Name, StringComparison.OrdinalIgnoreCase);

        // Tenant information
        result = result.Replace("{{TenantName}}", tenant.Name, StringComparison.OrdinalIgnoreCase);
        result = result.Replace("{{TenantEmail}}", tenant.ContactEmail, StringComparison.OrdinalIgnoreCase);
        result = result.Replace("{{TenantPhone}}", tenant.PhoneNumber ?? string.Empty, StringComparison.OrdinalIgnoreCase);

        return result;
    }
}
