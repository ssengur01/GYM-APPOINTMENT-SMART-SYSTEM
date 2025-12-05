using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Customer?> GetByIdWithPackagesAsync(int id)
    {
        // Note: Not using AsNoTracking() here as this method is used for updates
        // Using AsSplitQuery() to avoid cartesian explosion with collection includes
        return await _dbSet
            .AsSplitQuery()
            .Include(c => c.Packages)
                .ThenInclude(p => p.EducationPackage)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Customer>> GetActiveCustomersAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(c => c.IsActive)
            .ToListAsync();
    }

    public async Task<bool> HasActiveAppointmentsAsync(int customerId)
    {
        return await _context.Appointments
            .AsNoTracking()
            .AnyAsync(a => a.CustomerId == customerId && 
                          a.Status == AppointmentStatus.Scheduled);
    }

    public async Task<CustomerPackage?> GetActivePackageAsync(int customerId)
    {
        // Single include, no need for AsSplitQuery()
        return await _context.CustomerPackages
            .AsNoTracking()
            .Include(cp => cp.EducationPackage)
            .FirstOrDefaultAsync(cp => cp.CustomerId == customerId && 
                                      cp.IsActive &&
                                      cp.EndDate >= DateTime.UtcNow);
    }

    public async Task<int?> GetActivePackageWeeklyLessonCountAsync(int customerId)
    {
        return await _context.CustomerPackages
            .AsNoTracking()
            .Where(cp => cp.CustomerId == customerId && 
                        cp.IsActive &&
                        cp.EndDate >= DateTime.UtcNow)
            .Select(cp => cp.EducationPackage.WeeklyLessonCount)
            .FirstOrDefaultAsync();
    }

    public async Task<DateTime?> GetActivePackageEndDateAsync(int customerId)
    {
        return await _context.CustomerPackages
            .AsNoTracking()
            .Where(cp => cp.CustomerId == customerId && 
                        cp.IsActive &&
                        cp.EndDate >= DateTime.UtcNow)
            .Select(cp => cp.EndDate)
            .FirstOrDefaultAsync();
    }
}
