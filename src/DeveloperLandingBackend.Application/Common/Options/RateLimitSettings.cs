namespace DeveloperLandingBackend.Application.Common.Options;

public sealed class RateLimitSettings
{
    public const string SectionName = "RateLimit";

    public int WindowMinutes { get; init; } = 10;

    public int MaxRequests { get; init; } = 3;
}
