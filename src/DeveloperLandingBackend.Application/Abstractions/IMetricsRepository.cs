using DeveloperLandingBackend.Domain.Metrics;

namespace DeveloperLandingBackend.Application.Abstractions;

public interface IMetricsRepository
{
    Task<MetricsSnapshot> LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(MetricsSnapshot snapshot, CancellationToken cancellationToken = default);
}
