using System.Text.Json;
using System.Text.Json.Serialization;
using HealthChecksApi.HealthChecks;
using HealthChecksApi.Models;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// ─── Services ───────────────────────────────────────────────────────────────

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddOpenApi();

// Register HttpClient factory (used by ExternalServiceHealthCheck)
builder.Services.AddHttpClient("HealthCheck");

// ─── Health Checks ──────────────────────────────────────────────────────────

builder.Services.AddHealthChecks()

    // Custom check: database connectivity
    .AddCheck<DatabaseHealthCheck>(
        name: "database",
        failureStatus: HealthStatus.Unhealthy,
        tags: ["ready", "database"])

    // Custom check: external HTTP service
    .AddCheck<ExternalServiceHealthCheck>(
        name: "external-service",
        failureStatus: HealthStatus.Degraded,
        tags: ["ready", "external"])

    // Custom check: process memory usage
    .AddCheck<MemoryHealthCheck>(
        name: "memory",
        failureStatus: HealthStatus.Degraded,
        tags: ["live", "memory"]);

var app = builder.Build();

// ─── Middleware ──────────────────────────────────────────────────────────────

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// ─── Health Check Endpoints ──────────────────────────────────────────────────

// /healthz/live — liveness probe (is the process alive?)
// Only runs checks tagged "live"
app.MapHealthChecks("/healthz/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live"),
    ResultStatusCodes =
    {
        [HealthStatus.Healthy]   = StatusCodes.Status200OK,
        [HealthStatus.Degraded]  = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
    }
});

// /healthz/ready — readiness probe (is the app ready to serve traffic?)
// Runs checks tagged "ready"
app.MapHealthChecks("/healthz/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResultStatusCodes =
    {
        [HealthStatus.Healthy]   = StatusCodes.Status200OK,
        [HealthStatus.Degraded]  = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
    }
});

// /healthz — overall health endpoint (all checks, simple text response)
app.MapHealthChecks("/healthz", new HealthCheckOptions
{
    Predicate = _ => true,
    ResultStatusCodes =
    {
        [HealthStatus.Healthy]   = StatusCodes.Status200OK,
        [HealthStatus.Degraded]  = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
    }
});

// /healthz/detail — rich JSON response with all individual check results
app.MapHealthChecks("/healthz/detail", new HealthCheckOptions
{
    Predicate = _ => true,
    ResultStatusCodes =
    {
        [HealthStatus.Healthy]   = StatusCodes.Status200OK,
        [HealthStatus.Degraded]  = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
    },
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";

        var response = new HealthCheckResponse
        {
            Status      = report.Status.ToString(),
            CheckedAt   = DateTime.UtcNow,
            TotalDurationMs = report.TotalDuration.TotalMilliseconds,
            Checks      = report.Entries.Select(e => new HealthCheckEntry
            {
                Name        = e.Key,
                Status      = e.Value.Status.ToString(),
                Description = e.Value.Description,
                DurationMs  = e.Value.Duration.TotalMilliseconds,
                Tags        = e.Value.Tags,
                Data        = e.Value.Data.Count > 0 ? e.Value.Data : null,
                Exception   = e.Value.Exception?.Message
            })
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
});

app.MapControllers();

app.Run();

// Make Program partial for integration testing
public partial class Program { }
