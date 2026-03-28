using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HealthChecksApi.HealthChecks;

/// <summary>
/// Custom health check that monitors application memory usage.
/// Reports Degraded if usage exceeds the warning threshold, Unhealthy if it exceeds the critical threshold.
/// </summary>
public class MemoryHealthCheck : IHealthCheck
{
    private readonly ILogger<MemoryHealthCheck> _logger;

    // Thresholds in bytes (default: warn at 512 MB, critical at 1 GB)
    private const long DegradedThresholdBytes = 512L * 1024 * 1024;  // 512 MB
    private const long UnhealthyThresholdBytes = 1024L * 1024 * 1024; // 1 GB

    public MemoryHealthCheck(ILogger<MemoryHealthCheck> logger)
    {
        _logger = logger;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // GC.GetTotalMemory returns the total bytes allocated in managed memory.
        // For production monitoring, also consider Environment.WorkingSet or GC metrics.
        var allocatedBytes = GC.GetTotalMemory(forceFullCollection: false);
        var allocatedMb = allocatedBytes / (1024.0 * 1024.0);

        var data = new Dictionary<string, object>
        {
            { "check", "memory" },
            { "allocatedBytes", allocatedBytes },
            { "allocatedMB", Math.Round(allocatedMb, 2) },
            { "degradedThresholdMB", DegradedThresholdBytes / (1024.0 * 1024.0) },
            { "unhealthyThresholdMB", UnhealthyThresholdBytes / (1024.0 * 1024.0) }
        };

        if (allocatedBytes >= UnhealthyThresholdBytes)
        {
            _logger.LogError("Memory health check: UNHEALTHY — {AllocatedMB:F2} MB allocated.", allocatedMb);
            return Task.FromResult(HealthCheckResult.Unhealthy(
                description: $"Memory usage is critically high: {allocatedMb:F2} MB.",
                data: data));
        }

        if (allocatedBytes >= DegradedThresholdBytes)
        {
            _logger.LogWarning("Memory health check: DEGRADED — {AllocatedMB:F2} MB allocated.", allocatedMb);
            return Task.FromResult(HealthCheckResult.Degraded(
                description: $"Memory usage is elevated: {allocatedMb:F2} MB.",
                data: data));
        }

        _logger.LogInformation("Memory health check: HEALTHY — {AllocatedMB:F2} MB allocated.", allocatedMb);
        return Task.FromResult(HealthCheckResult.Healthy(
            description: $"Memory usage is normal: {allocatedMb:F2} MB.",
            data: data));
    }
}
