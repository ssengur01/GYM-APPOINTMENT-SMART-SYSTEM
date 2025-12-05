using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class EmailTemplateRepository : IEmailTemplateRepository
{
    private readonly ApplicationDbContext _context;

    public EmailTemplateRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EmailTemplate?> GetByTenantIdAsync(int tenantId)
    {
        return await _context.EmailTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && !t.IsDefault);
    }

    public async Task<EmailTemplate> CreateAsync(EmailTemplate template)
    {
        await _context.EmailTemplates.AddAsync(template);
        await _context.SaveChangesAsync();
        return template;
    }

    public async Task<EmailTemplate> UpdateAsync(EmailTemplate template)
    {
        _context.EmailTemplates.Update(template);
        await _context.SaveChangesAsync();
        return template;
    }

    public async Task<EmailTemplate?> GetDefaultTemplateAsync()
    {
        return await _context.EmailTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.IsDefault);
    }
}
