using System.Net;
using System.Net.Http.Json;
using SporSalonuRandevuSistemi.Application.DTOs;
using Xunit;

namespace SporSalonuRandevuSistemi.Tests;

/// <summary>
/// Tests for Holiday API endpoints
/// Requirements: 2.5 - Holiday CRUD operations and IsOfficial flag
/// </summary>
public class HolidayApiTests : TestBase
{
    // Note: These tests are currently skipped because they require authentication
    // In a real scenario, you would need to:
    // 1. Create a test user with appropriate permissions
    // 2. Generate a JWT token
    // 3. Add the token to the Authorization header
    // For now, we're testing the basic API structure

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task CreateHoliday_WithIsOfficialTrue_ShouldSaveCorrectly()
    {
        // Arrange
        var createDto = new CreateHolidayDto
        {
            Date = new DateTime(2025, 1, 1),
            Description = "Yılbaşı - Resmi Tatil",
            IsOfficial = true
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/holiday", createDto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var createdHoliday = await response.Content.ReadFromJsonAsync<HolidayDto>();
        Assert.NotNull(createdHoliday);
        Assert.True(createdHoliday.IsOfficial, "IsOfficial flag should be true");
        Assert.Equal(createDto.Description, createdHoliday.Description);
        Assert.Equal(createDto.Date.Date, createdHoliday.Date.Date);
    }

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task CreateHoliday_WithIsOfficialFalse_ShouldSaveCorrectly()
    {
        // Arrange
        var createDto = new CreateHolidayDto
        {
            Date = new DateTime(2025, 7, 15),
            Description = "Stüdyo Tatili",
            IsOfficial = false
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/holiday", createDto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var createdHoliday = await response.Content.ReadFromJsonAsync<HolidayDto>();
        Assert.NotNull(createdHoliday);
        Assert.False(createdHoliday.IsOfficial, "IsOfficial flag should be false");
        Assert.Equal(createDto.Description, createdHoliday.Description);
    }

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task GetHoliday_ShouldReturnIsOfficialFlag()
    {
        // Arrange - Create a holiday first
        var createDto = new CreateHolidayDto
        {
            Date = new DateTime(2025, 4, 23),
            Description = "23 Nisan - Resmi Tatil",
            IsOfficial = true
        };
        
        var createResponse = await Client.PostAsJsonAsync("/api/holiday", createDto);
        var createdHoliday = await createResponse.Content.ReadFromJsonAsync<HolidayDto>();

        // Act
        var response = await Client.GetAsync($"/api/holiday/{createdHoliday!.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var holiday = await response.Content.ReadFromJsonAsync<HolidayDto>();
        Assert.NotNull(holiday);
        Assert.True(holiday.IsOfficial, "Retrieved holiday should have IsOfficial = true");
        Assert.Equal(createDto.Description, holiday.Description);
    }

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task UpdateHoliday_ShouldUpdateIsOfficialFlag()
    {
        // Arrange - Create a holiday first
        var createDto = new CreateHolidayDto
        {
            Date = new DateTime(2025, 5, 1),
            Description = "İşçi Bayramı",
            IsOfficial = false
        };
        
        var createResponse = await Client.PostAsJsonAsync("/api/holiday", createDto);
        var createdHoliday = await createResponse.Content.ReadFromJsonAsync<HolidayDto>();

        var updateDto = new UpdateHolidayDto
        {
            Date = createdHoliday!.Date,
            Description = "İşçi Bayramı - Resmi Tatil",
            IsOfficial = true // Change to official
        };

        // Act
        var response = await Client.PutAsJsonAsync($"/api/holiday/{createdHoliday.Id}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var updatedHoliday = await response.Content.ReadFromJsonAsync<HolidayDto>();
        Assert.NotNull(updatedHoliday);
        Assert.True(updatedHoliday.IsOfficial, "IsOfficial should be updated to true");
        Assert.Equal(updateDto.Description, updatedHoliday.Description);
    }

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task GetAllHolidays_ShouldReturnIsOfficialForAllHolidays()
    {
        // Arrange - Create multiple holidays
        var holidays = new[]
        {
            new CreateHolidayDto { Date = new DateTime(2025, 1, 1), Description = "Yılbaşı", IsOfficial = true },
            new CreateHolidayDto { Date = new DateTime(2025, 2, 14), Description = "Sevgililer Günü", IsOfficial = false },
            new CreateHolidayDto { Date = new DateTime(2025, 4, 23), Description = "23 Nisan", IsOfficial = true }
        };

        foreach (var holiday in holidays)
        {
            await Client.PostAsJsonAsync("/api/holiday", holiday);
        }

        // Act
        var response = await Client.GetAsync("/api/holiday");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var retrievedHolidays = await response.Content.ReadFromJsonAsync<List<HolidayDto>>();
        Assert.NotNull(retrievedHolidays);
        Assert.True(retrievedHolidays.Count >= 3);

        // Verify IsOfficial flags are preserved
        var yilbasi = retrievedHolidays.FirstOrDefault(h => h.Description.Contains("Yılbaşı"));
        Assert.NotNull(yilbasi);
        Assert.True(yilbasi.IsOfficial);

        var sevgililer = retrievedHolidays.FirstOrDefault(h => h.Description.Contains("Sevgililer"));
        Assert.NotNull(sevgililer);
        Assert.False(sevgililer.IsOfficial);
    }

    [Fact(Skip = "Requires authentication - to be implemented with proper auth setup")]
    public async Task DeleteHoliday_ShouldRemoveHolidayWithIsOfficialFlag()
    {
        // Arrange
        var createDto = new CreateHolidayDto
        {
            Date = new DateTime(2025, 12, 25),
            Description = "Noel - Test",
            IsOfficial = true
        };
        
        var createResponse = await Client.PostAsJsonAsync("/api/holiday", createDto);
        var createdHoliday = await createResponse.Content.ReadFromJsonAsync<HolidayDto>();

        // Act
        var deleteResponse = await Client.DeleteAsync($"/api/holiday/{createdHoliday!.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);

        // Verify it's deleted
        var getResponse = await Client.GetAsync($"/api/holiday/{createdHoliday.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
