using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class DatabaseSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(ApplicationDbContext context, ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            // Veritabanı bağlantısını kontrol et
            if (!await _context.Database.CanConnectAsync())
            {
                _logger.LogError("Veritabanına bağlanılamadı. Seed işlemi atlanıyor.");
                return;
            }

            _logger.LogInformation("Seed data kontrolü başlıyor...");

            // SuperAdmin kullanıcısı var mı kontrol et
            var superAdminExists = await _context.Users
                .AnyAsync(u => u.Email == "superadmin@test.com");

            if (!superAdminExists)
            {
                _logger.LogInformation("SuperAdmin kullanıcısı bulunamadı. Oluşturuluyor...");
                await CreateSuperAdminAsync();
            }
            else
            {
                _logger.LogInformation("SuperAdmin kullanıcısı zaten mevcut.");
            }

            _logger.LogInformation("Seed data kontrolü tamamlandı.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Seed data oluşturulurken hata oluştu: {Message}", ex.Message);
        }
    }

    private async Task CreateSuperAdminAsync()
    {
        try
        {
            // Foreign Key constraint'i geçici olarak devre dışı bırak
            await _context.Database.ExecuteSqlRawAsync("ALTER TABLE Users NOCHECK CONSTRAINT FK_Users_Tenants_TenantId");
            
            // BCrypt ile şifre hash'le (Admin123!)
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!");

            var superAdmin = new User
            {
                Email = "superadmin@test.com",
                PasswordHash = passwordHash,
                Role = UserRole.SuperAdmin,
                IsActive = true,
                TenantId = 0 // SuperAdmin tenant'a bağlı değil (0 = no tenant)
            };

            _context.Users.Add(superAdmin);
            await _context.SaveChangesAsync();

            // Foreign Key constraint'i tekrar aktif et
            await _context.Database.ExecuteSqlRawAsync("ALTER TABLE Users CHECK CONSTRAINT FK_Users_Tenants_TenantId");

            _logger.LogInformation("SuperAdmin kullanıcısı başarıyla oluşturuldu: {Email}", superAdmin.Email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SuperAdmin oluşturulurken hata: {Message}", ex.Message);
            throw;
        }
    }
}
