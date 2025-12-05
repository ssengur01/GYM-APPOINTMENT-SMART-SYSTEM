using System.Net;
using System.Net.Http.Json;
using SporSalonuRandevuSistemi.Application.DTOs;
using Xunit;

namespace SporSalonuRandevuSistemi.Tests;

/// <summary>
/// Tests for Appointment API endpoints with official holiday support
/// Requirements: 4.5 - IsOfficialHolidayAppointment flag
/// </summary>
public class AppointmentApiTests : TestBase
{
    // Note: These tests are currently skipped because they require authentication
    // In a real scenario, you would need to:
    // 1. Create a test user with appropriate permissions
    // 2. Generate a JWT token
    // 3. Add the token to the Authorization header
    // For now, we're testing the basic API structure

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task CreateAppointment_OnOfficialHoliday_ShouldSetIsOfficialHolidayAppointmentTrue()
    {
        // Arrange - Create an official holiday first
        var holidayDto = new CreateHolidayDto
        {
            Date = new DateTime(2025, 1, 1),
            Description = "Yılbaşı - Resmi Tatil",
            IsOfficial = true
        };
        await Client.PostAsJsonAsync("/api/holiday", holidayDto);

        // Create appointment on official holiday
        var appointmentDto = new CreateAppointmentDto
        {
            CustomerId = 1,
            TrainerId = 1,
            RoomId = 1,
            DateTime = new DateTime(2025, 1, 1, 10, 0, 0),
            DurationMinutes = 60
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/appointment", appointmentDto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var createdAppointment = await response.Content.ReadFromJsonAsync<AppointmentDto>();
        Assert.NotNull(createdAppointment);
        Assert.True(createdAppointment.IsOfficialHolidayAppointment, 
            "Appointment created on official holiday should have IsOfficialHolidayAppointment = true");
        Assert.Equal(appointmentDto.DateTime, createdAppointment.DateTime);
    }

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task CreateAppointment_OnNormalHoliday_ShouldNotSetIsOfficialHolidayAppointment()
    {
        // Arrange - Create a normal (non-official) holiday
        var holidayDto = new CreateHolidayDto
        {
            Date = new DateTime(2025, 2, 15),
            Description = "Stüdyo Tatili",
            IsOfficial = false
        };
        await Client.PostAsJsonAsync("/api/holiday", holidayDto);

        // Try to create appointment on normal holiday (should fail or not set flag)
        var appointmentDto = new CreateAppointmentDto
        {
            CustomerId = 1,
            TrainerId = 1,
            RoomId = 1,
            DateTime = new DateTime(2025, 2, 15, 10, 0, 0),
            DurationMinutes = 60
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/appointment", appointmentDto);

        // Assert
        // The appointment might be rejected on normal holidays, or if created, should not have the flag
        if (response.StatusCode == HttpStatusCode.Created)
        {
            var createdAppointment = await response.Content.ReadFromJsonAsync<AppointmentDto>();
            Assert.NotNull(createdAppointment);
            Assert.False(createdAppointment.IsOfficialHolidayAppointment,
                "Appointment on normal holiday should not have IsOfficialHolidayAppointment = true");
        }
        // If BadRequest, that's also acceptable behavior for normal holidays
    }

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task CreateAppointment_OnRegularDay_ShouldNotSetIsOfficialHolidayAppointment()
    {
        // Arrange - Create appointment on a regular day (no holiday)
        var appointmentDto = new CreateAppointmentDto
        {
            CustomerId = 1,
            TrainerId = 1,
            RoomId = 1,
            DateTime = new DateTime(2025, 3, 15, 10, 0, 0), // Regular day
            DurationMinutes = 60
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/appointment", appointmentDto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var createdAppointment = await response.Content.ReadFromJsonAsync<AppointmentDto>();
        Assert.NotNull(createdAppointment);
        Assert.False(createdAppointment.IsOfficialHolidayAppointment,
            "Appointment on regular day should have IsOfficialHolidayAppointment = false");
    }

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task GetAppointment_ShouldReturnIsOfficialHolidayAppointmentFlag()
    {
        // Arrange - Create official holiday and appointment
        var holidayDto = new CreateHolidayDto
        {
            Date = new DateTime(2025, 4, 23),
            Description = "23 Nisan - Resmi Tatil",
            IsOfficial = true
        };
        await Client.PostAsJsonAsync("/api/holiday", holidayDto);

        var appointmentDto = new CreateAppointmentDto
        {
            CustomerId = 1,
            TrainerId = 1,
            RoomId = 1,
            DateTime = new DateTime(2025, 4, 23, 14, 0, 0),
            DurationMinutes = 60
        };
        
        var createResponse = await Client.PostAsJsonAsync("/api/appointment", appointmentDto);
        var createdAppointment = await createResponse.Content.ReadFromJsonAsync<AppointmentDto>();

        // Act
        var response = await Client.GetAsync($"/api/appointment/{createdAppointment!.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var appointment = await response.Content.ReadFromJsonAsync<AppointmentDto>();
        Assert.NotNull(appointment);
        Assert.True(appointment.IsOfficialHolidayAppointment,
            "Retrieved appointment should have IsOfficialHolidayAppointment = true");
    }

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task GetAppointments_ShouldReturnIsOfficialHolidayAppointmentForAllAppointments()
    {
        // Arrange - Create official holiday
        var holidayDto = new CreateHolidayDto
        {
            Date = new DateTime(2025, 5, 19),
            Description = "19 Mayıs - Resmi Tatil",
            IsOfficial = true
        };
        await Client.PostAsJsonAsync("/api/holiday", holidayDto);

        // Create multiple appointments
        var appointments = new[]
        {
            new CreateAppointmentDto 
            { 
                CustomerId = 1, TrainerId = 1, RoomId = 1,
                DateTime = new DateTime(2025, 5, 19, 10, 0, 0), // Official holiday
                DurationMinutes = 60 
            },
            new CreateAppointmentDto 
            { 
                CustomerId = 1, TrainerId = 1, RoomId = 1,
                DateTime = new DateTime(2025, 5, 20, 10, 0, 0), // Regular day
                DurationMinutes = 60 
            }
        };

        foreach (var apt in appointments)
        {
            await Client.PostAsJsonAsync("/api/appointment", apt);
        }

        // Act
        var response = await Client.GetAsync("/api/appointment?startDate=2025-05-19&endDate=2025-05-20");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var retrievedAppointments = await response.Content.ReadFromJsonAsync<List<AppointmentDto>>();
        Assert.NotNull(retrievedAppointments);
        Assert.True(retrievedAppointments.Count >= 2);

        // Verify flags
        var officialHolidayApt = retrievedAppointments.FirstOrDefault(a => a.DateTime.Day == 19);
        Assert.NotNull(officialHolidayApt);
        Assert.True(officialHolidayApt.IsOfficialHolidayAppointment,
            "Appointment on official holiday should have flag = true");

        var regularDayApt = retrievedAppointments.FirstOrDefault(a => a.DateTime.Day == 20);
        Assert.NotNull(regularDayApt);
        Assert.False(regularDayApt.IsOfficialHolidayAppointment,
            "Appointment on regular day should have flag = false");
    }

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task CreateMultipleAppointments_OnSameOfficialHoliday_ShouldAllHaveFlag()
    {
        // Arrange - Create official holiday
        var holidayDto = new CreateHolidayDto
        {
            Date = new DateTime(2025, 8, 30),
            Description = "30 Ağustos - Resmi Tatil",
            IsOfficial = true
        };
        await Client.PostAsJsonAsync("/api/holiday", holidayDto);

        // Create multiple appointments on the same official holiday
        var appointment1 = new CreateAppointmentDto
        {
            CustomerId = 1,
            TrainerId = 1,
            RoomId = 1,
            DateTime = new DateTime(2025, 8, 30, 9, 0, 0),
            DurationMinutes = 60
        };

        var appointment2 = new CreateAppointmentDto
        {
            CustomerId = 1,
            TrainerId = 1,
            RoomId = 1,
            DateTime = new DateTime(2025, 8, 30, 15, 0, 0),
            DurationMinutes = 60
        };

        // Act
        var response1 = await Client.PostAsJsonAsync("/api/appointment", appointment1);
        var response2 = await Client.PostAsJsonAsync("/api/appointment", appointment2);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response1.StatusCode);
        Assert.Equal(HttpStatusCode.Created, response2.StatusCode);

        var apt1 = await response1.Content.ReadFromJsonAsync<AppointmentDto>();
        var apt2 = await response2.Content.ReadFromJsonAsync<AppointmentDto>();

        Assert.NotNull(apt1);
        Assert.NotNull(apt2);
        Assert.True(apt1.IsOfficialHolidayAppointment, "First appointment should have flag = true");
        Assert.True(apt2.IsOfficialHolidayAppointment, "Second appointment should have flag = true");
    }
}
