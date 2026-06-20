namespace DeveloperLandingBackend.Application.Health.Dtos;

public sealed record HealthResponseDto(
    string Status,
    string MetricsStorage,
    string RateLimitStorage,
    bool EmailConfigured,
    bool AiConfigured,
    bool FallbackAvailable);
