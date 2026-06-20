using DeveloperLandingBackend.Domain.Contacts;

namespace DeveloperLandingBackend.Domain.Metrics;

public sealed class MetricsSnapshot
{
    public long AcceptedRequests { get; set; }

    public long ValidationFailures { get; set; }

    public long RateLimitedRequests { get; set; }

    public long AiFallbacks { get; set; }

    public long EmailSuccesses { get; set; }

    public long EmailFailures { get; set; }

    public Dictionary<RequestClassification, long> Classifications { get; set; } = new();

    public Dictionary<Sentiment, long> Sentiments { get; set; } = new();

    public DateTimeOffset LastUpdatedUtc { get; set; } = DateTimeOffset.UtcNow;
}
