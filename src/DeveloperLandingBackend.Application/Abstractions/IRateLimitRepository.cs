using DeveloperLandingBackend.Domain.RateLimiting;

namespace DeveloperLandingBackend.Application.Abstractions;

public interface IRateLimitRepository
{
    Task<IReadOnlyCollection<RateLimitRecord>> LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(IReadOnlyCollection<RateLimitRecord> records, CancellationToken cancellationToken = default);
}
