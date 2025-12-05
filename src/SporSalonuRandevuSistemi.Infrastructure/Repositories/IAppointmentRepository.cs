using SporSalonuRandevuSistemi.Domain.Entities;

namespace SporSalonuRandevuSistemi.Infrastructure.Repositories;

public interface IAppointmentRepository : IRepository<Appointment>
{
    Task<Appointment?> GetByIdWithDetailsAsync(int id);
    Task<IEnumerable<Appointment>> GetAppointmentsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<Appointment>> GetCustomerAppointmentsForWeekAsync(int customerId, DateTime weekStart);
    Task<int> GetWeeklyAppointmentCountAsync(int customerId, DateTime weekStart);
    Task<IEnumerable<Appointment>> GetTrainerAppointmentsAsync(int trainerId, DateTime date);
    Task<IEnumerable<Appointment>> GetRoomAppointmentsAsync(int roomId, DateTime date);
    Task<IEnumerable<Appointment>> GetAppointmentsByCustomerAndDateRangeAsync(int customerId, DateTime startDate, DateTime endDate, bool excludeCompensation = false);
}
