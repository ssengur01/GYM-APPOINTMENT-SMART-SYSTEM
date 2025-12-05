using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface IEmailTemplateRepository
{
    Task<EmailTemplate?> GetByTenantIdAsync(int tenantId);
    Task<EmailTemplate> CreateAsync(EmailTemplate template);
    Task<EmailTemplate> UpdateAsync(EmailTemplate template);
    Task<EmailTemplate?> GetDefaultTemplateAsync();
}
