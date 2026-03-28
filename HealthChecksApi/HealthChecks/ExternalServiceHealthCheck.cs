using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HealthChecksApi.HealthChecks;

/// <summary>
/// Custom health check that verifies connectivity to an external HTTP service (e.g., a downstream API).
/// </summary>
public class ExternalServiceHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ExternalServiceHealthCheck> _logger;

    public ExternalServiceHealthCheck(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<ExternalServiceHealthCheck> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var url = _configuration["ExternalService:HealthUrl"]
                  ?? "https://httpbin.org/status/200";

        try
        {
            var client = _httpClientFactory.CreateClient("HealthCheck");
            client.Timeout = TimeSpan.FromSeconds(5);

            var response = await client.GetAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("External service health check passed. URL: {Url}, Status: {Status}", url, (int)response.StatusCode);

                return HealthCheckResult.Healthy(
                    description: $"External service is reachable. HTTP {(int)response.StatusCode}.",
                    data: new Dictionary<string, object>
                    {
                        { "check", "external-service" },
                        { "url", url },
                        { "statusCode", (int)response.StatusCode }
                    });
            }

            _logger.LogWarning("External service returned non-success status. URL: {Url}, Status: {Status}", url, (int)response.StatusCode);

            return HealthCheckResult.Degraded(
                description: $"External service returned HTTP {(int)response.StatusCode}.",
                data: new Dictionary<string, object>
                {
                    { "check", "external-service" },
                    { "url", url },
                    { "statusCode", (int)response.StatusCode }
                });
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "External service health check failed. URL: {Url}", url);

            return HealthCheckResult.Unhealthy(
                description: "External service is unreachable.",
                exception: ex,
                data: new Dictionary<string, object>
                {
                    { "check", "external-service" },
                    { "url", url }
                });
        }
    }
}
