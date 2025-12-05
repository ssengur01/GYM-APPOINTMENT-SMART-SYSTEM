using SporSalonuRandevuSistemi.Application.DTOs;

namespace SporSalonuRandevuSistemi.Application.Interfaces;

public interface ITrainerService
{
    Task<TrainerDto> CreateTrainerAsync(CreateTrainerDto dto);
    Task<TrainerDto> GetTrainerByIdAsync(int id);
    Task<TrainerDto?> GetTrainerByUserIdAsync(int userId);
    Task<List<TrainerDto>> GetAllTrainersAsync();
    Task<List<TrainerDto>> GetActiveTrainersAsync();
    Task<TrainerDto> UpdateTrainerAsync(UpdateTrainerDto dto);
    Task<bool> DeleteTrainerAsync(int id);
}
