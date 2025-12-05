using System.Globalization;
using SporSalonuRandevuSistemi.Application.DTOs;
using SporSalonuRandevuSistemi.Application.Interfaces;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Repositories;

namespace SporSalonuRandevuSistemi.Infrastructure.Services;

/// <summary>
/// Service for generating calendar views with occupancy information.
/// Requirements: 13.1, 13.2, 13.3, 13.4
/// </summary>
public class CalendarService : ICalendarService
{
    private readonly IRoomRepository _roomRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IAvailabilityService _availabilityService;

    // Standard business hours (can be made configurable)
    private const int StartHour = 8;
    private const int EndHour = 22;

    public CalendarService(
        IRoomRepository roomRepository,
        IAppointmentRepository appointmentRepository,
        IAvailabilityService availabilityService)
    {
        _roomRepository = roomRepository;
        _appointmentRepository = appointmentRepository;
        _availabilityService = availabilityService;
    }

    /// <summary>
    /// Gets a daily calendar view with all rooms and hourly time slots.
    /// Requirement 13.1: Display all salonlar with hourly time slots and occupancy information
    /// Requirement 13.4: Show dolu sayısı, boş sayısı, and toplam kapasite with color coding
    /// </summary>
    public async Task<DailyCalendarViewDto> GetDailyViewAsync(DateTime date)
    {
        var rooms = await _roomRepository.GetActiveRoomsAsync();
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);
        
        var appointments = await _appointmentRepository.GetAppointmentsByDateRangeAsync(startOfDay, endOfDay);

        var view = new DailyCalendarViewDto
        {
            Date = date.Date,
            Rooms = rooms.Select(r => new RoomDto
            {
                Id = r.Id,
                Name = r.Name,
                Capacity = r.Capacity,
                IsActive = r.IsActive
            }).ToList(),
            TimeSlots = GenerateTimeSlots()
        };

        // Group appointments by room and hour for faster lookup
        var appointmentsByRoomAndHour = appointments
            .Where(a => a.Status == AppointmentStatus.Scheduled)
            .GroupBy(a => new { a.RoomId, Hour = a.DateTime.Hour })
            .ToDictionary(
                g => g.Key,
                g => g.ToList()
            );

        // Generate cells for each room and time slot
        foreach (var room in rooms)
        {
            for (int hour = StartHour; hour < EndHour; hour++)
            {
                var cellDateTime = new DateTime(date.Year, date.Month, date.Day, hour, 0, 0);
                
                // Get appointments for this cell
                var key = new { RoomId = room.Id, Hour = hour };
                var cellAppointments = appointmentsByRoomAndHour.ContainsKey(key)
                    ? appointmentsByRoomAndHour[key].Select(a => MapToAppointmentDto(a)).ToList()
                    : new List<AppointmentDto>();

                // Calculate availability without calling service (faster)
                var occupiedCount = cellAppointments.Count;
                var totalCapacity = room.Capacity;
                var availableCount = Math.Max(0, totalCapacity - occupiedCount);
                
                var status = occupiedCount == 0 ? AvailabilityStatus.Available :
                            occupiedCount >= totalCapacity ? AvailabilityStatus.Full :
                            AvailabilityStatus.AlmostFull;

                var cell = new CalendarCellDto
                {
                    RoomId = room.Id,
                    RoomName = room.Name,
                    DateTime = cellDateTime,
                    OccupiedCount = occupiedCount,
                    AvailableCount = availableCount,
                    TotalCapacity = totalCapacity,
                    Status = status,
                    Appointments = cellAppointments
                };

                var cellKey = view.GetCellKey(room.Id, hour);
                view.Cells[cellKey] = cell;
            }
        }

        return view;
    }

    /// <summary>
    /// Gets a weekly calendar view with 7 days.
    /// Requirement 13.2: Display seven days with all salonlar and their occupancy status
    /// </summary>
    public async Task<WeeklyCalendarViewDto> GetWeeklyViewAsync(DateTime weekStartDate)
    {
        // Ensure we start on Monday
        var startOfWeek = weekStartDate.Date;
        while (startOfWeek.DayOfWeek != DayOfWeek.Monday)
        {
            startOfWeek = startOfWeek.AddDays(-1);
        }

        var view = new WeeklyCalendarViewDto
        {
            WeekStartDate = startOfWeek,
            WeekEndDate = startOfWeek.AddDays(6)
        };

        // Generate daily views for each day of the week
        for (int i = 0; i < 7; i++)
        {
            var currentDate = startOfWeek.AddDays(i);
            var dailyView = await GetDailyViewAsync(currentDate);
            view.Days.Add(dailyView);
        }

        return view;
    }

    /// <summary>
    /// Gets a monthly calendar view with daily summaries.
    /// Requirement 13.3: Display a monthly calendar with daily occupancy summaries
    /// </summary>
    public async Task<MonthlyCalendarViewDto> GetMonthlyViewAsync(int year, int month)
    {
        var firstDayOfMonth = new DateTime(year, month, 1);
        var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        
        var appointments = await _appointmentRepository.GetAppointmentsByDateRangeAsync(
            firstDayOfMonth, 
            lastDayOfMonth.AddDays(1));

        var rooms = await _roomRepository.GetActiveRoomsAsync();
        var totalCapacityPerHour = rooms.Sum(r => r.Capacity);

        var view = new MonthlyCalendarViewDto
        {
            Year = year,
            Month = month,
            MonthName = CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.GetMonthName(month)
        };

        // Generate daily summaries
        for (var date = firstDayOfMonth; date <= lastDayOfMonth; date = date.AddDays(1))
        {
            var dayAppointments = appointments
                .Where(a => a.DateTime.Date == date.Date && a.Status == AppointmentStatus.Scheduled)
                .ToList();

            var totalAppointments = dayAppointments.Count;
            
            // Calculate total occupancy across all hours and rooms
            var totalOccupancy = dayAppointments.Count;
            
            // Calculate total capacity for the day (hours * rooms * capacity)
            var businessHours = EndHour - StartHour;
            var totalCapacity = totalCapacityPerHour * businessHours;

            var summary = new DailySummaryDto
            {
                Date = date,
                TotalAppointments = totalAppointments,
                TotalOccupancy = totalOccupancy,
                TotalCapacity = totalCapacity,
                OverallStatus = DetermineOverallStatus(totalOccupancy, totalCapacity)
            };

            view.DailySummaries.Add(summary);
        }

        return view;
    }

    /// <summary>
    /// Generates time slots for the daily view.
    /// </summary>
    private List<TimeSlotDto> GenerateTimeSlots()
    {
        var timeSlots = new List<TimeSlotDto>();
        
        for (int hour = StartHour; hour < EndHour; hour++)
        {
            timeSlots.Add(new TimeSlotDto
            {
                Hour = hour,
                DisplayTime = $"{hour:D2}:00"
            });
        }

        return timeSlots;
    }

    /// <summary>
    /// Maps an Appointment entity to AppointmentDto.
    /// </summary>
    private AppointmentDto MapToAppointmentDto(Domain.Entities.Appointment appointment)
    {
        return new AppointmentDto
        {
            Id = appointment.Id,
            TenantId = appointment.TenantId,
            CustomerId = appointment.CustomerId,
            CustomerName = appointment.Customer != null 
                ? $"{appointment.Customer.FirstName} {appointment.Customer.LastName}" 
                : string.Empty,
            TrainerId = appointment.TrainerId,
            TrainerName = appointment.Trainer != null 
                ? $"{appointment.Trainer.FirstName} {appointment.Trainer.LastName}" 
                : string.Empty,
            RoomId = appointment.RoomId,
            RoomName = appointment.Room?.Name ?? string.Empty,
            DateTime = appointment.DateTime,
            DurationMinutes = appointment.DurationMinutes,
            Status = appointment.Status,
            IsCompensation = appointment.IsCompensation,
            CompensationCreditId = appointment.CompensationCreditId,
            IsHolidayWork = appointment.IsHolidayWork,
            AttendanceConfirmed = appointment.AttendanceConfirmed,
            AttendanceConfirmedAt = appointment.AttendanceConfirmedAt,
            CreatedAt = appointment.CreatedAt
        };
    }

    /// <summary>
    /// Determines the overall availability status for a day.
    /// </summary>
    private AvailabilityStatus DetermineOverallStatus(int occupancy, int capacity)
    {
        if (capacity == 0)
        {
            return AvailabilityStatus.Full;
        }

        var occupancyPercentage = (double)occupancy / capacity;

        if (occupancyPercentage >= 1.0)
        {
            return AvailabilityStatus.Full; // Kırmızı: Dolu
        }
        else if (occupancyPercentage >= 0.7)
        {
            return AvailabilityStatus.AlmostFull; // Sarı: Dolmak üzere
        }
        else
        {
            return AvailabilityStatus.Available; // Yeşil: Boş
        }
    }
}
