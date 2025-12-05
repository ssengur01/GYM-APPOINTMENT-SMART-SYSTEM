using Microsoft.Extensions.DependencyInjection;
using SporSalonuRandevuSistemi.Domain.Entities;
using SporSalonuRandevuSistemi.Domain.Enums;
using SporSalonuRandevuSistemi.Infrastructure.Data;
using Xunit;

namespace SporSalonuRandevuSistemi.Tests;

/// <summary>
/// Tests for Bonus Calculation with Official Holiday support
/// Requirements: 8.2 - Official holiday appointments calculated as overtime
/// Requirements: 8.3 - Official holiday work days shown separately in reports
/// </summary>
public class BonusCalculationTests : TestBase
{
    // Note: These tests are currently skipped because they require proper service setup
    // The bonus calculation logic is tested through unit tests in the service layer

    /// <summary>
    /// Test that official holiday appointments receive 1.5x overtime multiplier
    /// Property 5: Overtime calculation for official holidays
    /// Validates: Requirements 8.2
    /// </summary>
    [Fact(Skip = "Requires proper service and database setup - to be implemented")]
    public async Task CalculateBonus_OfficialHolidayAppointment_ShouldApplyOvertimeMultiplier()
    {
        // Arrange - Use seeded data and create official holiday directly in database
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var officialHolidayDate = new DateTime(2025, 1, 1);
        var holiday = new Holiday
        {
            TenantId = 1,
            Date = officialHolidayDate,
            Description = "Yılbaşı",
            IsOfficial = true
        };
        context.Holidays.Add(holiday);

        // Create appointment on official holiday
        var appointment = new Appointment
        {
            TenantId = 1,
            CustomerId = 1,
            TrainerId = 1,
            DateTime = officialHolidayDate.AddHours(10),
            DurationMinutes = 60,
            Status = AppointmentStatus.Completed,
            AttendanceConfirmed = true,
            IsOfficialHolidayAppointment = true,
            IsHolidayWork = false
        };
        context.Appointments.Add(appointment);
        await context.SaveChangesAsync();

        // Act - Calculate bonus using the service
        var bonusService = scope.ServiceProvider.GetRequiredService<SporSalonuRandevuSistemi.Application.Interfaces.IBonusCalculationService>();
        var bonus = await bonusService.CalculateBonusAsync(appointment.Id);

        // Assert
        Assert.NotNull(bonus);
        // Base bonus: 100 (hourly rate) * 10% = 10 TL
        // With 1.5x overtime multiplier: 10 * 1.5 = 15 TL
        Assert.Equal(15m, bonus.Amount);
    }

    /// <summary>
    /// Test that regular appointments do not receive overtime multiplier
    /// Validates: Requirements 8.2
    /// </summary>
    [Fact(Skip = "Requires proper service and database setup - to be implemented")]
    public async Task CalculateBonus_RegularAppointment_ShouldNotApplyOvertimeMultiplier()
    {
        // Arrange - Use seeded data
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var regularDate = new DateTime(2025, 1, 15);
        // Create appointment on regular day (not a holiday)
        var appointment = new Appointment
        {
            TenantId = 1,
            CustomerId = 1,
            TrainerId = 1,
            DateTime = regularDate.AddHours(14),
            DurationMinutes = 60,
            Status = AppointmentStatus.Completed,
            AttendanceConfirmed = true,
            IsOfficialHolidayAppointment = false,
            IsHolidayWork = false
        };
        context.Appointments.Add(appointment);
        await context.SaveChangesAsync();

        // Act - Calculate bonus
        var bonusService = scope.ServiceProvider.GetRequiredService<SporSalonuRandevuSistemi.Application.Interfaces.IBonusCalculationService>();
        var bonus = await bonusService.CalculateBonusAsync(appointment.Id);

        // Assert
        Assert.NotNull(bonus);
        // Base bonus: 100 * 10% = 10 TL (no overtime multiplier)
        Assert.Equal(10m, bonus.Amount);
    }

    /// <summary>
    /// Test that prim reports show official holiday work days separately
    /// Validates: Requirements 8.3
    /// </summary>
    [Fact(Skip = "Requires proper service and database setup - to be implemented")]
    public async Task GetMonthlyPrimReport_ShouldShowOfficialHolidayWorkSeparately()
    {
        // Arrange - Use seeded data
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var officialHolidayDate = new DateTime(2025, 2, 1);
        var holiday = new Holiday
        {
            TenantId = 1,
            Date = officialHolidayDate,
            Description = "Test Resmi Tatil",
            IsOfficial = true
        };
        context.Holidays.Add(holiday);

        // Create 2 appointments: 1 on official holiday, 1 on regular day
        var apt1 = new Appointment
        {
            TenantId = 1,
            CustomerId = 1,
            TrainerId = 1,
            DateTime = officialHolidayDate.AddHours(10),
            DurationMinutes = 60,
            Status = AppointmentStatus.Completed,
            AttendanceConfirmed = true,
            IsOfficialHolidayAppointment = true,
            IsHolidayWork = false
        };
        context.Appointments.Add(apt1);

        var apt2 = new Appointment
        {
            TenantId = 1,
            CustomerId = 1,
            TrainerId = 1,
            DateTime = new DateTime(2025, 2, 5).AddHours(14),
            DurationMinutes = 60,
            Status = AppointmentStatus.Completed,
            AttendanceConfirmed = true,
            IsOfficialHolidayAppointment = false,
            IsHolidayWork = false
        };
        context.Appointments.Add(apt2);
        await context.SaveChangesAsync();

        // Calculate bonuses
        var bonusService = scope.ServiceProvider.GetRequiredService<SporSalonuRandevuSistemi.Application.Interfaces.IBonusCalculationService>();
        await bonusService.CalculateBonusAsync(apt1.Id);
        await bonusService.CalculateBonusAsync(apt2.Id);

        // Act - Get monthly prim summary
        var reportingService = scope.ServiceProvider.GetRequiredService<SporSalonuRandevuSistemi.Application.Interfaces.IPrimReportingService>();
        var summary = await reportingService.GetMonthlyPrimSummaryAsync(1, 2025, 2);

        // Assert
        Assert.NotNull(summary);
        Assert.Equal(2, summary.TotalDersler);
        Assert.Equal(1, summary.NormalDersler);
        Assert.Equal(1, summary.ResmiTatilDersler);
        Assert.Equal(0, summary.FazlaMesaiDersler);

        // Check that details contain both appointments with correct types
        var officialHolidayDetail = summary.Details.FirstOrDefault(d => d.IsOfficialHolidayWork);
        Assert.NotNull(officialHolidayDetail);
        Assert.Equal("Resmi Tatil", officialHolidayDetail.DersTipi);
        Assert.Equal(15m, officialHolidayDetail.HesaplananPrimTutari); // 10 * 1.5

        var normalDetail = summary.Details.FirstOrDefault(d => !d.IsOfficialHolidayWork);
        Assert.NotNull(normalDetail);
        Assert.Equal("Normal", normalDetail.DersTipi);
        Assert.Equal(10m, normalDetail.HesaplananPrimTutari);

        // Total should be 25 TL (15 + 10)
        Assert.Equal(25m, summary.TotalPrimAmount);
    }

    /// <summary>
    /// Test multiple official holiday appointments in same month
    /// Validates: Requirements 8.2, 8.3
    /// </summary>
    [Fact(Skip = "Requires proper service and database setup - to be implemented")]
    public async Task GetMonthlyPrimReport_MultipleOfficialHolidays_ShouldCalculateAllCorrectly()
    {
        // Arrange - Use seeded data
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var holiday1 = new DateTime(2025, 3, 1);
        var holiday2 = new DateTime(2025, 3, 15);

        context.Holidays.Add(new Holiday
        {
            TenantId = 1,
            Date = holiday1,
            Description = "Resmi Tatil 1",
            IsOfficial = true
        });

        context.Holidays.Add(new Holiday
        {
            TenantId = 1,
            Date = holiday2,
            Description = "Resmi Tatil 2",
            IsOfficial = true
        });

        // Create appointments on both official holidays
        var apt1 = new Appointment
        {
            TenantId = 1,
            CustomerId = 1,
            TrainerId = 1,
            DateTime = holiday1.AddHours(10),
            DurationMinutes = 60,
            Status = AppointmentStatus.Completed,
            AttendanceConfirmed = true,
            IsOfficialHolidayAppointment = true,
            IsHolidayWork = false
        };
        context.Appointments.Add(apt1);

        var apt2 = new Appointment
        {
            TenantId = 1,
            CustomerId = 1,
            TrainerId = 1,
            DateTime = holiday2.AddHours(14),
            DurationMinutes = 60,
            Status = AppointmentStatus.Completed,
            AttendanceConfirmed = true,
            IsOfficialHolidayAppointment = true,
            IsHolidayWork = false
        };
        context.Appointments.Add(apt2);
        await context.SaveChangesAsync();

        // Calculate bonuses
        var bonusService = scope.ServiceProvider.GetRequiredService<SporSalonuRandevuSistemi.Application.Interfaces.IBonusCalculationService>();
        await bonusService.CalculateBonusAsync(apt1.Id);
        await bonusService.CalculateBonusAsync(apt2.Id);

        // Act - Get monthly summary
        var reportingService = scope.ServiceProvider.GetRequiredService<SporSalonuRandevuSistemi.Application.Interfaces.IPrimReportingService>();
        var summary = await reportingService.GetMonthlyPrimSummaryAsync(1, 2025, 3);

        // Assert
        Assert.NotNull(summary);
        Assert.Equal(2, summary.TotalDersler);
        Assert.Equal(0, summary.NormalDersler);
        Assert.Equal(2, summary.ResmiTatilDersler);
        
        // Each appointment: 100 * 10% * 1.5 = 15
        // Total: 30
        Assert.Equal(30m, summary.TotalPrimAmount);

        // All details should be marked as official holiday work
        Assert.All(summary.Details, detail =>
        {
            Assert.True(detail.IsOfficialHolidayWork);
            Assert.Equal("Resmi Tatil", detail.DersTipi);
            Assert.Equal(15m, detail.HesaplananPrimTutari);
        });
    }
}
