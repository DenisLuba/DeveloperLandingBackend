using DeveloperLandingBackend.Application.Metrics.Dtos;
using DeveloperLandingBackend.Domain.Contacts;
using DeveloperLandingBackend.Domain.Metrics;

namespace DeveloperLandingBackend.Application.Abstractions;

public interface IMetricsService
{
    Task RecordValidationFailureAsync(CancellationToken cancellationToken = default);

    Task RecordRateLimitedAsync(CancellationToken cancellationToken = default);

    Task RecordAcceptedAsync(AiAnalysisResult analysis, EmailDeliveryResult emailDelivery, CancellationToken cancellationToken = default);

    Task RecordAiFallbackAsync(CancellationToken cancellationToken = default);

    Task RecordEmailOutcomeAsync(EmailDeliveryResult emailDelivery, CancellationToken cancellationToken = default);

    Task<MetricsSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default);

    Task<MetricsResponseDto> GetMetricsAsync(CancellationToken cancellationToken = default);
}
