namespace DeveloperLandingBackend.Api.Options;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string MetricsPath { get; init; } = "data/metrics.json";

    public string RateLimitPath { get; init; } = "data/rate-limit.json";
}
