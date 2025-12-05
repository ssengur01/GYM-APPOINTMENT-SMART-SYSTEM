using Microsoft.Extensions.Logging;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;
using System.Diagnostics;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

public class ShiftAssignmentService : IShiftAssignmentService
{
    private readonly IShiftRotationService _shiftRotationService;
    private readonly IShiftRepository _shiftRepository;
    private readonly ILogger<ShiftAssignmentService> _logger;

    public ShiftAssignmentService(
        IShiftRotationService shiftRotationService,
        IShiftRepository shiftRepository,
        ILogger<ShiftAssignmentService> logger)
    {
        _shiftRotationService = shiftRotationService;
        _shiftRepository = shiftRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<ShiftAssignmentDto>> AssignMonthlyShiftsAsync(AssignMonthlyShiftsDto dto)
    {
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation(
            "Aylık vardiya ataması başlatıldı. TrainerId: {TrainerId}, Year: {Year}, Month: {Month}, UseRotation: {UseRotation}, StartingShiftId: {StartingShiftId}",
            dto?.TrainerId, dto?.Year, dto?.Month, dto?.UseRotation, dto?.StartingShiftId);

        try
        {
            // Validate DTO is not null
            if (dto == null)
            {
                _logger.LogError("Aylık vardiya ataması başarısız: DTO null");
                throw new ArgumentNullException(nameof(dto), "Atama bilgileri gereklidir");
            }

            // Validate required fields (Requirement 5.1)
            if (dto.TrainerId <= 0)
            {
                _logger.LogError("Aylık vardiya ataması başarısız: Geçersiz TrainerId. TrainerId: {TrainerId}", dto.TrainerId);
                throw new ArgumentException("Eğitmen ID gereklidir", nameof(dto.TrainerId));
            }

            if (dto.Year < 2020 || dto.Year > 2100)
            {
                _logger.LogError("Aylık vardiya ataması başarısız: Geçersiz Year. Year: {Year}", dto.Year);
                throw new ArgumentException("Geçerli bir yıl giriniz", nameof(dto.Year));
            }

            if (dto.Month < 1 || dto.Month > 12)
            {
                _logger.LogError("Aylık vardiya ataması başarısız: Geçersiz Month. Month: {Month}", dto.Month);
                throw new ArgumentException("Ay 1-12 arasında olmalıdır", nameof(dto.Month));
            }

            // Validate rotation requirements (Requirement 5.3)
            if (dto.UseRotation && !dto.StartingShiftId.HasValue)
            {
                _logger.LogError("Aylık vardiya ataması başarısız: Rotasyon aktif ancak başlangıç vardiyası yok");
                throw new ArgumentException("Rotasyon için başlangıç vardiyası seçilmelidir", nameof(dto.StartingShiftId));
            }

            if (dto.UseRotation && dto.StartingShiftId.HasValue && dto.StartingShiftId.Value <= 0)
            {
                _logger.LogError("Aylık vardiya ataması başarısız: Geçersiz StartingShiftId. StartingShiftId: {StartingShiftId}", dto.StartingShiftId);
                throw new ArgumentException("Geçerli bir başlangıç vardiyası seçiniz", nameof(dto.StartingShiftId));
            }

            // Use the rotation service to generate assignments with new parameters
            var assignments = await _shiftRotationService.GenerateMonthlyRotationAsync(
                dto.TrainerId, 
                dto.Year, 
                dto.Month, 
                dto.UseRotation, 
                dto.StartingShiftId);
            
            var result = assignments.Select(MapToDto).ToList();

            stopwatch.Stop();
            _logger.LogInformation(
                "Aylık vardiya ataması başarıyla tamamlandı. TrainerId: {TrainerId}, Year: {Year}, Month: {Month}, AssignmentCount: {AssignmentCount}, Duration: {Duration}ms",
                dto.TrainerId, dto.Year, dto.Month, result.Count, stopwatch.ElapsedMilliseconds);

            return result;
        }
        catch (InvalidOperationException ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex,
                "Aylık vardiya ataması başarısız (Business Logic Error). TrainerId: {TrainerId}, Year: {Year}, Month: {Month}, Duration: {Duration}ms, Error: {ErrorMessage}",
                dto?.TrainerId, dto?.Year, dto?.Month, stopwatch.ElapsedMilliseconds, ex.Message);
            // Re-throw business logic exceptions with Turkish messages
            throw new InvalidOperationException(ex.Message, ex);
        }
        catch (ArgumentException ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex,
                "Aylık vardiya ataması başarısız (Validation Error). TrainerId: {TrainerId}, Year: {Year}, Month: {Month}, Duration: {Duration}ms, Error: {ErrorMessage}",
                dto?.TrainerId, dto?.Year, dto?.Month, stopwatch.ElapsedMilliseconds, ex.Message);
            // Re-throw validation exceptions
            throw new ArgumentException(ex.Message, ex.ParamName, ex);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex,
                "Aylık vardiya ataması başarısız (Unexpected Error). TrainerId: {TrainerId}, Year: {Year}, Month: {Month}, Duration: {Duration}ms, Error: {ErrorMessage}",
                dto?.TrainerId, dto?.Year, dto?.Month, stopwatch.ElapsedMilliseconds, ex.Message);
            // Wrap unexpected exceptions with context
            throw new InvalidOperationException(
                $"Vardiya ataması sırasında bir hata oluştu: {ex.Message}", 
                ex);
        }
    }

    public async Task<IEnumerable<ShiftAssignmentDto>> GetTrainerShiftsAsync(int trainerId, DateTime startDate, DateTime endDate)
    {
        _logger.LogDebug(
            "Eğitmen vardiyaları getiriliyor. TrainerId: {TrainerId}, StartDate: {StartDate}, EndDate: {EndDate}",
            trainerId, startDate.ToString("yyyy-MM-dd"), endDate.ToString("yyyy-MM-dd"));

        var assignments = await _shiftRepository.GetTrainerShiftsAsync(trainerId, startDate, endDate);
        var result = assignments.Select(MapToDto).ToList();

        _logger.LogDebug(
            "Eğitmen vardiyaları getirildi. TrainerId: {TrainerId}, Count: {Count}",
            trainerId, result.Count);

        return result;
    }

    public async Task<ShiftAssignmentDto?> GetTrainerShiftForDateAsync(int trainerId, DateTime date)
    {
        _logger.LogDebug(
            "Eğitmen vardiyası getiriliyor. TrainerId: {TrainerId}, Date: {Date}",
            trainerId, date.ToString("yyyy-MM-dd"));

        var assignment = await _shiftRepository.GetTrainerShiftForDateAsync(trainerId, date);
        var result = assignment != null ? MapToDto(assignment) : null;

        if (result == null)
        {
            _logger.LogDebug(
                "Eğitmen vardiyası bulunamadı. TrainerId: {TrainerId}, Date: {Date}",
                trainerId, date.ToString("yyyy-MM-dd"));
        }

        return result;
    }

    public async Task<ShiftAssignmentDto> CreateShiftAssignmentAsync(CreateShiftAssignmentDto dto)
    {
        _logger.LogInformation(
            "Manuel vardiya ataması oluşturuluyor. TrainerId: {TrainerId}, ShiftDefinitionId: {ShiftDefinitionId}, Date: {Date}",
            dto.TrainerId, dto.ShiftDefinitionId, dto.Date.ToString("yyyy-MM-dd"));

        try
        {
            // Validate trainer exists
            var trainer = await _shiftRepository.GetTrainerByIdAsync(dto.TrainerId);
            if (trainer == null)
            {
                _logger.LogError("Eğitmen bulunamadı. TrainerId: {TrainerId}", dto.TrainerId);
                throw new ArgumentException("Belirtilen eğitmen bulunamadı", nameof(dto.TrainerId));
            }

            // Validate shift definition exists
            var shiftDefinition = await _shiftRepository.GetShiftDefinitionByIdAsync(dto.ShiftDefinitionId);
            if (shiftDefinition == null)
            {
                _logger.LogError("Vardiya tanımı bulunamadı. ShiftDefinitionId: {ShiftDefinitionId}", dto.ShiftDefinitionId);
                throw new ArgumentException("Belirtilen vardiya tanımı bulunamadı", nameof(dto.ShiftDefinitionId));
            }

            // Check if assignment already exists for this trainer and date
            var existingAssignment = await _shiftRepository.GetTrainerShiftForDateAsync(dto.TrainerId, dto.Date);
            if (existingAssignment != null)
            {
                _logger.LogWarning(
                    "Bu tarih için zaten vardiya ataması var. TrainerId: {TrainerId}, Date: {Date}, ExistingAssignmentId: {ExistingAssignmentId}",
                    dto.TrainerId, dto.Date.ToString("yyyy-MM-dd"), existingAssignment.Id);
                throw new InvalidOperationException("Bu eğitmen için bu tarihte zaten bir vardiya ataması bulunmaktadır");
            }

            // Create new assignment
            var assignment = new ShiftAssignment
            {
                TenantId = trainer.TenantId,
                TrainerId = dto.TrainerId,
                ShiftDefinitionId = dto.ShiftDefinitionId,
                Date = dto.Date.Date, // Ensure only date part
                IsHoliday = dto.IsHoliday,
                IsOvertimeWork = dto.IsOvertimeWork
            };

            var created = await _shiftRepository.CreateShiftAssignmentAsync(assignment);

            _logger.LogInformation(
                "Manuel vardiya ataması başarıyla oluşturuldu. AssignmentId: {AssignmentId}, TrainerId: {TrainerId}, Date: {Date}",
                created.Id, dto.TrainerId, dto.Date.ToString("yyyy-MM-dd"));

            return MapToDto(created);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            _logger.LogError(ex,
                "Manuel vardiya ataması oluşturma başarısız. TrainerId: {TrainerId}, Error: {ErrorMessage}",
                dto.TrainerId, ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Manuel vardiya ataması oluşturma sırasında beklenmeyen hata. TrainerId: {TrainerId}, Error: {ErrorMessage}",
                dto.TrainerId, ex.Message);
            throw new InvalidOperationException($"Vardiya ataması oluşturma başarısız: {ex.Message}", ex);
        }
    }

    public async Task<ShiftAssignmentDto?> UpdateShiftAssignmentAsync(int id, UpdateShiftAssignmentDto dto)
    {
        _logger.LogInformation(
            "Vardiya ataması güncelleniyor. AssignmentId: {AssignmentId}, NewShiftDefinitionId: {ShiftDefinitionId}",
            id, dto.ShiftDefinitionId);

        try
        {
            // Get existing assignment
            var assignment = await _shiftRepository.GetShiftAssignmentByIdAsync(id);
            if (assignment == null)
            {
                _logger.LogWarning("Vardiya ataması bulunamadı. AssignmentId: {AssignmentId}", id);
                return null;
            }

            // Validate new shift definition exists
            var shiftDefinition = await _shiftRepository.GetShiftDefinitionByIdAsync(dto.ShiftDefinitionId);
            if (shiftDefinition == null)
            {
                _logger.LogError("Vardiya tanımı bulunamadı. ShiftDefinitionId: {ShiftDefinitionId}", dto.ShiftDefinitionId);
                throw new ArgumentException("Belirtilen vardiya tanımı bulunamadı", nameof(dto.ShiftDefinitionId));
            }

            // If date is being changed, check for conflicts
            if (dto.Date.HasValue && dto.Date.Value.Date != assignment.Date.Date)
            {
                var existingAssignment = await _shiftRepository.GetTrainerShiftForDateAsync(assignment.TrainerId, dto.Date.Value);
                if (existingAssignment != null && existingAssignment.Id != id)
                {
                    _logger.LogWarning(
                        "Yeni tarih için zaten vardiya ataması var. TrainerId: {TrainerId}, NewDate: {NewDate}, ExistingAssignmentId: {ExistingAssignmentId}",
                        assignment.TrainerId, dto.Date.Value.ToString("yyyy-MM-dd"), existingAssignment.Id);
                    throw new InvalidOperationException("Bu eğitmen için yeni tarihte zaten bir vardiya ataması bulunmaktadır");
                }
                assignment.Date = dto.Date.Value.Date;
            }

            // Update assignment
            assignment.ShiftDefinitionId = dto.ShiftDefinitionId;
            assignment.IsHoliday = dto.IsHoliday;
            assignment.IsOvertimeWork = dto.IsOvertimeWork;

            var updated = await _shiftRepository.UpdateShiftAssignmentAsync(assignment);

            _logger.LogInformation(
                "Vardiya ataması başarıyla güncellendi. AssignmentId: {AssignmentId}, NewShiftDefinitionId: {ShiftDefinitionId}",
                id, dto.ShiftDefinitionId);

            return MapToDto(updated);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            _logger.LogError(ex,
                "Vardiya ataması güncelleme başarısız. AssignmentId: {AssignmentId}, Error: {ErrorMessage}",
                id, ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Vardiya ataması güncelleme sırasında beklenmeyen hata. AssignmentId: {AssignmentId}, Error: {ErrorMessage}",
                id, ex.Message);
            throw new InvalidOperationException($"Vardiya ataması güncelleme başarısız: {ex.Message}", ex);
        }
    }

    public async Task<ShiftAssignmentDto?> GetShiftAssignmentByIdAsync(int id)
    {
        _logger.LogDebug("Vardiya ataması getiriliyor. AssignmentId: {AssignmentId}", id);

        var assignment = await _shiftRepository.GetShiftAssignmentByIdAsync(id);
        var result = assignment != null ? MapToDto(assignment) : null;

        if (result == null)
        {
            _logger.LogDebug("Vardiya ataması bulunamadı. AssignmentId: {AssignmentId}", id);
        }

        return result;
    }

    public async Task<bool> DeleteShiftAssignmentAsync(int id)
    {
        _logger.LogInformation("Vardiya ataması siliniyor. AssignmentId: {AssignmentId}", id);

        try
        {
            var result = await _shiftRepository.DeleteShiftAssignmentAsync(id);

            if (result)
            {
                _logger.LogInformation("Vardiya ataması başarıyla silindi. AssignmentId: {AssignmentId}", id);
            }
            else
            {
                _logger.LogWarning("Vardiya ataması silinemedi. AssignmentId: {AssignmentId}", id);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Vardiya ataması silme sırasında hata oluştu. AssignmentId: {AssignmentId}, Error: {ErrorMessage}",
                id, ex.Message);
            throw;
        }
    }

    private static ShiftAssignmentDto MapToDto(ShiftAssignment entity)
    {
        return new ShiftAssignmentDto
        {
            Id = entity.Id,
            TenantId = entity.TenantId,
            TrainerId = entity.TrainerId,
            ShiftDefinitionId = entity.ShiftDefinitionId,
            Date = entity.Date,
            IsHoliday = entity.IsHoliday,
            IsOvertimeWork = entity.IsOvertimeWork,
            ShiftName = entity.ShiftDefinition?.Name ?? string.Empty,
            StartTime = entity.ShiftDefinition?.StartTime ?? TimeSpan.Zero,
            EndTime = entity.ShiftDefinition?.EndTime ?? TimeSpan.Zero
        };
    }
}
