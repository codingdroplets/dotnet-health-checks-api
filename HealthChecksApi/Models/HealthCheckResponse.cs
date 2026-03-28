namespace HealthChecksApi.Models;

/// <summary>
/// Structured response model for the custom /healthz/detail endpoint.
/// Provides a JSON-serializable view of all health check results.
/// </summary>
public class HealthCheckResponse
{
    /// <summary>Overall status of the application: Healthy, Degraded, or Unhealthy.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>UTC timestamp of when this health check was evaluated.</summary>
    public DateTime CheckedAt { get; set; }

    /// <summary>Total duration in milliseconds for all checks.</summary>
    public double TotalDurationMs { get; set; }

    /// <summary>Individual health check results.</summary>
    public IEnumerable<HealthCheckEntry> Checks { get; set; } = [];
}

/// <summary>
/// Represents a single health check entry in the response.
/// </summary>
public class HealthCheckEntry
{
    /// <summary>Registered name of the health check.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Status: Healthy, Degraded, or Unhealthy.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Human-readable description of the result.</summary>
    public string? Description { get; set; }

    /// <summary>Duration of this individual check in milliseconds.</summary>
    public double DurationMs { get; set; }

    /// <summary>Tags associated with this health check.</summary>
    public IEnumerable<string> Tags { get; set; } = [];

    /// <summary>Additional diagnostic data from the check.</summary>
    public IReadOnlyDictionary<string, object>? Data { get; set; }

    /// <summary>Exception message, if the check threw an exception.</summary>
    public string? Exception { get; set; }
}
