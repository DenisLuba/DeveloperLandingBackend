namespace DeveloperLandingBackend.Domain.RateLimiting;

public sealed class RateLimitRecord
{
    public string Identity { get; init; } = string.Empty;

    public List<DateTimeOffset> Attempts { get; init; } = [];

    public DateTimeOffset? LastRejectedAtUtc { get; set; }
}
