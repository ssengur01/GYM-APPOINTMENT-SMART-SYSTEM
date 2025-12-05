using System.Net;
using System.Text.Json;
using Xunit;

namespace SporSalonuRandevuSistemi.Tests;

/// <summary>
/// Tests for the /health endpoint
/// </summary>
public class HealthCheckTests : TestBase
{
    [Fact]
    public async Task HealthEndpoint_ReturnsHealthyStatus()
    {
        // Act
        var response = await Client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var content = await response.Content.ReadAsStringAsync();
        var healthResponse = JsonSerializer.Deserialize<HealthCheckResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(healthResponse);
        Assert.Equal("healthy", healthResponse.Status);
        Assert.Equal("connected", healthResponse.Database);
        Assert.True(healthResponse.Timestamp <= DateTime.UtcNow);
        Assert.True(healthResponse.Timestamp >= DateTime.UtcNow.AddMinutes(-1));
    }

    [Fact]
    public async Task HealthEndpoint_ReturnsJsonContentType()
    {
        // Act
        var response = await Client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("application/json", response.Content.Headers.ContentType?.ToString());
    }

    [Fact]
    public async Task HealthEndpoint_DoesNotRequireAuthentication()
    {
        // Arrange - Create a client without authentication headers
        var unauthenticatedClient = Factory.CreateClient();

        // Act
        var response = await unauthenticatedClient.GetAsync("/health");

        // Assert - Should still return 200 OK without authentication
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private class HealthCheckResponse
    {
        public string Status { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Database { get; set; } = string.Empty;
    }
}
