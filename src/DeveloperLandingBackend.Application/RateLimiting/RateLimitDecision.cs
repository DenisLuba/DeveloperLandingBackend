namespace DeveloperLandingBackend.Application.RateLimiting;

public sealed record RateLimitDecision(
    bool IsAllowed,
    DateTimeOffset? RetryAfterUtc);
