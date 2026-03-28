using HealthChecksApi.HealthChecks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging.Abstractions;

namespace HealthChecksApi.Tests.HealthChecks;

public class DatabaseHealthCheckTests
{
    private static DatabaseHealthCheck CreateCheck(string? connectionString = "Server=localhost;Database=Test;")
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(connectionString is null
                ? new Dictionary<string, string?>()
                : new Dictionary<string, string?> { ["ConnectionStrings:DefaultConnection"] = connectionString })
            .Build();

        return new DatabaseHealthCheck(config, NullLogger<DatabaseHealthCheck>.Instance);
    }

    [Fact]
    public async Task CheckHealthAsync_WithConnectionString_ReturnsHealthy()
    {
        // Arrange
        var check = CreateCheck("Server=localhost;Database=Test;Trusted_Connection=True;");

        // Act
        var result = await check.CheckHealthAsync(
            new HealthCheckContext { Registration = new HealthCheckRegistration("database", check, HealthStatus.Unhealthy, []) },
            CancellationToken.None);

        // Assert
        Assert.Equal(HealthStatus.Healthy, result.Status);
        Assert.Contains("reachable", result.Description, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CheckHealthAsync_WithoutConnectionString_ReturnsDegraded()
    {
        // Arrange
        var check = CreateCheck(null);

        // Act
        var result = await check.CheckHealthAsync(
            new HealthCheckContext { Registration = new HealthCheckRegistration("database", check, HealthStatus.Unhealthy, []) },
            CancellationToken.None);

        // Assert
        Assert.Equal(HealthStatus.Degraded, result.Status);
        Assert.Contains("not configured", result.Description, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CheckHealthAsync_HealthyResult_ContainsDiagnosticData()
    {
        // Arrange
        var check = CreateCheck("Server=localhost;Database=Test;Trusted_Connection=True;");

        // Act
        var result = await check.CheckHealthAsync(
            new HealthCheckContext { Registration = new HealthCheckRegistration("database", check, HealthStatus.Unhealthy, []) },
            CancellationToken.None);

        // Assert
        Assert.True(result.Data.ContainsKey("check"));
        Assert.Equal("database", result.Data["check"]);
    }
}
