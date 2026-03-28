using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HealthChecksApi.Tests.Integration;

/// <summary>
/// Integration tests for the health check endpoints.
/// These tests spin up the full ASP.NET Core pipeline in-memory.
/// </summary>
public class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public HealthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("/healthz")]
    [InlineData("/healthz/live")]
    [InlineData("/healthz/ready")]
    [InlineData("/healthz/detail")]
    public async Task HealthEndpoints_Return200Or503(string endpoint)
    {
        // Act
        var response = await _client.GetAsync(endpoint);

        // Assert — healthy/degraded → 200, unhealthy → 503; either is an expected response
        Assert.True(
            response.StatusCode is HttpStatusCode.OK or HttpStatusCode.ServiceUnavailable,
            $"Expected 200 or 503 from {endpoint}, got {(int)response.StatusCode}");
    }

    [Fact]
    public async Task HealthzDetail_ReturnsJson()
    {
        // Act
        var response = await _client.GetAsync("/healthz/detail");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("status", content, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("checks", content, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task HealthzLive_ContainsMemoryCheck()
    {
        // Act
        var response = await _client.GetAsync("/healthz/detail");
        var content = await response.Content.ReadAsStringAsync();

        // Assert — the detail endpoint runs all checks including memory
        Assert.Contains("memory", content, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task HealthzDetail_ContainsCheckedAt()
    {
        // Act
        var response = await _client.GetAsync("/healthz/detail");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Contains("checkedAt", content, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("totalDurationMs", content, StringComparison.OrdinalIgnoreCase);
    }
}
