using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Metrics.Dtos;
using DeveloperLandingBackend.Domain.Contacts;
using DeveloperLandingBackend.Domain.Metrics;

namespace DeveloperLandingBackend.Application.Metrics;

public sealed class MetricsService : IMetricsService
{
    private readonly IMetricsRepository _repository;

    public MetricsService(IMetricsRepository repository)
    {
        _repository = repository;
    }

    public Task RecordValidationFailureAsync(CancellationToken cancellationToken = default)
    {
        return UpdateAsync(snapshot => snapshot.ValidationFailures++, cancellationToken);
    }

    public Task RecordRateLimitedAsync(CancellationToken cancellationToken = default)
    {
        return UpdateAsync(snapshot => snapshot.RateLimitedRequests++, cancellationToken);
    }

    public Task RecordAcceptedAsync(AiAnalysisResult analysis, EmailDeliveryResult emailDelivery, CancellationToken cancellationToken = default)
    {
        return UpdateAsync(snapshot =>
        {
            snapshot.AcceptedRequests++;
            Increment(snapshot.Classifications, analysis.Classification);
            Increment(snapshot.Sentiments, analysis.Sentiment);

            if (analysis.UsedFallback)
            {
                snapshot.AiFallbacks++;
            }

            if (emailDelivery.Success)
            {
                snapshot.EmailSuccesses++;
            }
            else
            {
                snapshot.EmailFailures++;
            }
        }, cancellationToken);
    }

    public Task RecordAiFallbackAsync(CancellationToken cancellationToken = default)
    {
        return UpdateAsync(snapshot => snapshot.AiFallbacks++, cancellationToken);
    }

    public Task RecordEmailOutcomeAsync(EmailDeliveryResult emailDelivery, CancellationToken cancellationToken = default)
    {
        return UpdateAsync(snapshot =>
        {
            if (emailDelivery.Success)
            {
                snapshot.EmailSuccesses++;
            }
            else
            {
                snapshot.EmailFailures++;
            }
        }, cancellationToken);
    }

    public Task<MetricsSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        return _repository.LoadAsync(cancellationToken);
    }

    public async Task<MetricsResponseDto> GetMetricsAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await _repository.LoadAsync(cancellationToken);

        return new MetricsResponseDto(
            snapshot.AcceptedRequests,
            snapshot.ValidationFailures,
            snapshot.RateLimitedRequests,
            snapshot.AiFallbacks,
            snapshot.EmailSuccesses,
            snapshot.EmailFailures,
            snapshot.Classifications.ToDictionary(item => item.Key.ToString(), item => item.Value),
            snapshot.Sentiments.ToDictionary(item => item.Key.ToString(), item => item.Value),
            snapshot.LastUpdatedUtc);
    }

    private static void Increment<TKey>(IDictionary<TKey, long> counters, TKey key)
        where TKey : notnull
    {
        counters[key] = counters.TryGetValue(key, out var value) ? value + 1 : 1;
    }

    private async Task UpdateAsync(Action<MetricsSnapshot> update, CancellationToken cancellationToken)
    {
        var snapshot = await _repository.LoadAsync(cancellationToken);
        update(snapshot);
        snapshot.LastUpdatedUtc = DateTimeOffset.UtcNow;
        await _repository.SaveAsync(snapshot, cancellationToken);
    }
}
