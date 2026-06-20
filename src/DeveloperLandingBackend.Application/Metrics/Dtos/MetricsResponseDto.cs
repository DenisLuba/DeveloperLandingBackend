namespace DeveloperLandingBackend.Application.Metrics.Dtos;

public sealed record MetricsResponseDto(
    long AcceptedRequests,
    long ValidationFailures,
    long RateLimitedRequests,
    long AiFallbacks,
    long EmailSuccesses,
    long EmailFailures,
    IReadOnlyDictionary<string, long> Classifications,
    IReadOnlyDictionary<string, long> Sentiments,
    DateTimeOffset LastUpdatedUtc);
