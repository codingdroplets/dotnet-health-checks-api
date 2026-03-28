using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HealthChecksApi.HealthChecks;

/// <summary>
/// Custom health check that verifies the application can reach a simulated database.
/// In a real application, replace this with an actual database connection check.
/// </summary>
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<DatabaseHealthCheck> _logger;

    public DatabaseHealthCheck(IConfiguration configuration, ILogger<DatabaseHealthCheck> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Simulate checking a database connection.
            // In production, replace with:
            //   await using var connection = new SqlConnection(connectionString);
            //   await connection.OpenAsync(cancellationToken);
            //   using var cmd = connection.CreateCommand();
            //   cmd.CommandText = "SELECT 1";
            //   await cmd.ExecuteScalarAsync(cancellationToken);

            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                _logger.LogWarning("Database connection string is not configured.");
                return HealthCheckResult.Degraded(
                    description: "Database connection string is not configured.",
                    data: new Dictionary<string, object>
                    {
                        { "check", "database" },
                        { "status", "degraded" }
                    });
            }

            // Simulate a successful async database ping
            await Task.Delay(5, cancellationToken);

            _logger.LogInformation("Database health check passed.");

            return HealthCheckResult.Healthy(
                description: "Database is reachable and responding.",
                data: new Dictionary<string, object>
                {
                    { "check", "database" },
                    { "status", "healthy" },
                    { "latencyMs", 5 }
                });
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database health check failed.");

            return HealthCheckResult.Unhealthy(
                description: "Database is unreachable.",
                exception: ex,
                data: new Dictionary<string, object>
                {
                    { "check", "database" },
                    { "status", "unhealthy" }
                });
        }
    }
}
