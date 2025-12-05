using Microsoft.EntityFrameworkCore;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class TrainerService : ITrainerService
{
    private readonly ApplicationDbContext _context;
    private readonly ITrainerRepository _trainerRepository;
    private readonly ITenantService _tenantService;

    public TrainerService(
        ApplicationDbContext context,
        ITrainerRepository trainerRepository,
        ITenantService tenantService)
    {
        _context = context;
        _trainerRepository = trainerRepository;
        _tenantService = tenantService;
    }

    public async Task<TrainerDto> CreateTrainerAsync(CreateTrainerDto dto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(dto.FirstName))
            throw new ArgumentException("Eğitmen adı gereklidir", nameof(dto.FirstName));

        if (string.IsNullOrWhiteSpace(dto.LastName))
            throw new ArgumentException("Eğitmen soyadı gereklidir", nameof(dto.LastName));

        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new ArgumentException("E-posta gereklidir", nameof(dto.Email));

        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new ArgumentException("Şifre gereklidir", nameof(dto.Password));

        var tenantId = _tenantService.GetCurrentTenantId();
        if (tenantId == 0)
            throw new InvalidOperationException("Tenant bilgisi bulunamadı");

        // Check if email already exists
        var existingUser = await _context.Users
            .AnyAsync(u => u.Email == dto.Email);

        if (existingUser)
            throw new InvalidOperationException("Bu e-posta adresi zaten kullanılıyor");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Create user for the trainer
            var user = new User
            {
                TenantId = tenantId,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 10),
                Role = UserRole.Trainer,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Create trainer
            var trainer = new Trainer
            {
                TenantId = tenantId,
                UserId = user.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber ?? string.Empty,
                IsActive = true
            };

            await _trainerRepository.AddAsync(trainer);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return new TrainerDto
            {
                Id = trainer.Id,
                TenantId = trainer.TenantId,
                UserId = trainer.UserId,
                FirstName = trainer.FirstName,
                LastName = trainer.LastName,
                PhoneNumber = trainer.PhoneNumber,
                Email = user.Email,
                IsActive = trainer.IsActive
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<TrainerDto> GetTrainerByIdAsync(int id)
    {
        var trainer = await _trainerRepository.GetByIdWithDetailsAsync(id);

        if (trainer == null)
            throw new KeyNotFoundException($"Eğitmen bulunamadı: {id}");

        return new TrainerDto
        {
            Id = trainer.Id,
            TenantId = trainer.TenantId,
            UserId = trainer.UserId,
            FirstName = trainer.FirstName,
            LastName = trainer.LastName,
            PhoneNumber = trainer.PhoneNumber,
            Email = trainer.User?.Email ?? string.Empty,
            IsActive = trainer.IsActive
        };
    }

    public async Task<TrainerDto?> GetTrainerByUserIdAsync(int userId)
    {
        var trainer = await _context.Trainers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.UserId == userId);

        if (trainer == null)
            return null;

        return new TrainerDto
        {
            Id = trainer.Id,
            TenantId = trainer.TenantId,
            UserId = trainer.UserId,
            FirstName = trainer.FirstName,
            LastName = trainer.LastName,
            PhoneNumber = trainer.PhoneNumber,
            Email = trainer.User?.Email ?? string.Empty,
            IsActive = trainer.IsActive
        };
    }

    public async Task<List<TrainerDto>> GetAllTrainersAsync()
    {
        var trainers = await _context.Trainers
            .Include(t => t.User)
            .ToListAsync();

        return trainers.Select(t => new TrainerDto
        {
            Id = t.Id,
            TenantId = t.TenantId,
            UserId = t.UserId,
            FirstName = t.FirstName,
            LastName = t.LastName,
            PhoneNumber = t.PhoneNumber,
            Email = t.User?.Email ?? string.Empty,
            IsActive = t.IsActive
        }).ToList();
    }

    public async Task<List<TrainerDto>> GetActiveTrainersAsync()
    {
        var trainers = await _trainerRepository.GetActiveTrainersAsync();

        return trainers.Select(t => new TrainerDto
        {
            Id = t.Id,
            TenantId = t.TenantId,
            UserId = t.UserId,
            FirstName = t.FirstName,
            LastName = t.LastName,
            PhoneNumber = t.PhoneNumber,
            Email = string.Empty, // Will need to load separately if needed
            IsActive = t.IsActive
        }).ToList();
    }

    public async Task<TrainerDto> UpdateTrainerAsync(UpdateTrainerDto dto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(dto.FirstName))
            throw new ArgumentException("Eğitmen adı gereklidir", nameof(dto.FirstName));

        if (string.IsNullOrWhiteSpace(dto.LastName))
            throw new ArgumentException("Eğitmen soyadı gereklidir", nameof(dto.LastName));

        var trainer = await _trainerRepository.GetByIdWithDetailsAsync(dto.Id);

        if (trainer == null)
            throw new KeyNotFoundException($"Eğitmen bulunamadı: {dto.Id}");

        // Update trainer information
        trainer.FirstName = dto.FirstName;
        trainer.LastName = dto.LastName;
        trainer.PhoneNumber = dto.PhoneNumber ?? string.Empty;
        trainer.IsActive = dto.IsActive;

        // Update password if provided
        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            var user = await _context.Users.FindAsync(trainer.UserId);
            if (user != null)
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 10);
                user.Email = dto.Email; // Update email too
                _context.Users.Update(user);
            }
        }
        else if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            // Update only email if no password provided
            var user = await _context.Users.FindAsync(trainer.UserId);
            if (user != null)
            {
                user.Email = dto.Email;
                _context.Users.Update(user);
            }
        }

        await _trainerRepository.UpdateAsync(trainer);
        await _context.SaveChangesAsync();

        return new TrainerDto
        {
            Id = trainer.Id,
            TenantId = trainer.TenantId,
            UserId = trainer.UserId,
            FirstName = trainer.FirstName,
            LastName = trainer.LastName,
            PhoneNumber = trainer.PhoneNumber,
            Email = trainer.User?.Email ?? string.Empty,
            IsActive = trainer.IsActive
        };
    }

    public async Task<bool> DeleteTrainerAsync(int id)
    {
        var trainer = await _trainerRepository.GetByIdAsync(id);

        if (trainer == null)
            throw new KeyNotFoundException($"Eğitmen bulunamadı: {id}");

        // Check for active appointments (referential integrity)
        var hasActiveAppointments = await _trainerRepository.HasActiveAppointmentsAsync(id);

        if (hasActiveAppointments)
            throw new InvalidOperationException("Aktif randevuları olan eğitmen silinemez");

        // Hard delete - remove from database
        // IMPORTANT: Delete trainer FIRST, then user (because of foreign key constraint)
        var userId = trainer.UserId;
        
        // First delete trainer
        await _trainerRepository.DeleteAsync(trainer);
        await _context.SaveChangesAsync();

        // Then delete associated user
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        return true;
    }
}
