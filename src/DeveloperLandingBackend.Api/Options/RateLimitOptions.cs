namespace DeveloperLandingBackend.Api.Options;

public sealed class RateLimitOptions
{
    public const string SectionName = "RateLimit";

    public int WindowMinutes { get; init; } = 10;

    public int MaxRequests { get; init; } = 3;
}
