using HealthChecksApi.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging.Abstractions;

namespace HealthChecksApi.Tests.HealthChecks;

public class MemoryHealthCheckTests
{
    private static MemoryHealthCheck CreateCheck() =>
        new(NullLogger<MemoryHealthCheck>.Instance);

    [Fact]
    public async Task CheckHealthAsync_NormalMemoryUsage_ReturnsHealthyOrDegraded()
    {
        // Arrange
        var check = CreateCheck();
        var context = new HealthCheckContext
        {
            Registration = new HealthCheckRegistration("memory", check, HealthStatus.Degraded, [])
        };

        // Act
        var result = await check.CheckHealthAsync(context, CancellationToken.None);

        // Assert — in a test environment, memory is expected to be well below thresholds
        Assert.True(result.Status is HealthStatus.Healthy or HealthStatus.Degraded);
        Assert.True(result.Data.ContainsKey("allocatedBytes"));
        Assert.True(result.Data.ContainsKey("allocatedMB"));
    }

    [Fact]
    public async Task CheckHealthAsync_AlwaysIncludesThresholdData()
    {
        // Arrange
        var check = CreateCheck();
        var context = new HealthCheckContext
        {
            Registration = new HealthCheckRegistration("memory", check, HealthStatus.Degraded, [])
        };

        // Act
        var result = await check.CheckHealthAsync(context, CancellationToken.None);

        // Assert
        Assert.True(result.Data.ContainsKey("degradedThresholdMB"));
        Assert.True(result.Data.ContainsKey("unhealthyThresholdMB"));
        Assert.NotNull(result.Description);
    }

    [Fact]
    public async Task CheckHealthAsync_ReturnsDiagnosticCheckKey()
    {
        // Arrange
        var check = CreateCheck();
        var context = new HealthCheckContext
        {
            Registration = new HealthCheckRegistration("memory", check, HealthStatus.Degraded, [])
        };

        // Act
        var result = await check.CheckHealthAsync(context, CancellationToken.None);

        // Assert
        Assert.Equal("memory", result.Data["check"]);
    }
}
