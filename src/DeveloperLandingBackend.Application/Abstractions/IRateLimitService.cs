using DeveloperLandingBackend.Application.RateLimiting;

namespace DeveloperLandingBackend.Application.Abstractions;

public interface IRateLimitService
{
    Task<RateLimitDecision> CheckAsync(string requestIdentity, CancellationToken cancellationToken = default);
}
