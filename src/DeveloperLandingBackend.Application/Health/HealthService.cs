using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Health.Dtos;
using Microsoft.Extensions.Configuration;

namespace DeveloperLandingBackend.Application.Health;

public sealed class HealthService : IHealthService
{
    private readonly IConfiguration _configuration;

    public HealthService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<HealthResponseDto> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        var metricsStorage = GetStorageStatus(_configuration["Storage:MetricsPath"]);
        var rateLimitStorage = GetStorageStatus(_configuration["Storage:RateLimitPath"]);
        var emailConfigured = HasValue("Email:Host") && HasValue("Email:From") && HasValue("Email:To");
        var aiConfigured = HasValue("OpenAI:ApiKey");
        const bool fallbackAvailable = true;

        var status = metricsStorage == "ready" && rateLimitStorage == "ready"
            ? emailConfigured && aiConfigured ? "healthy" : "degraded"
            : "unhealthy";

        return Task.FromResult(new HealthResponseDto(
            status,
            metricsStorage,
            rateLimitStorage,
            emailConfigured,
            aiConfigured,
            fallbackAvailable));
    }

    private bool HasValue(string key)
    {
        return !string.IsNullOrWhiteSpace(_configuration[key]);
    }

    private static string GetStorageStatus(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return "missing_path";
        }

        try
        {
            var fullPath = Path.GetFullPath(path);
            var directory = Path.GetDirectoryName(fullPath);

            if (string.IsNullOrWhiteSpace(directory))
            {
                return "unavailable";
            }

            Directory.CreateDirectory(directory);
            return "ready";
        }
        catch
        {
            return "unavailable";
        }
    }
}
