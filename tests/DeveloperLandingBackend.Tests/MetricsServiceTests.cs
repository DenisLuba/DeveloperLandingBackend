using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Metrics;
using DeveloperLandingBackend.Domain.Contacts;
using DeveloperLandingBackend.Domain.Metrics;

namespace DeveloperLandingBackend.Tests;

public sealed class MetricsServiceTests
{
    [Fact]
    public async Task RecordAcceptedAsync_increments_aggregate_counters()
    {
        var repository = new InMemoryMetricsRepository();
        var service = new MetricsService(repository);

        await service.RecordAcceptedAsync(
            new AiAnalysisResult(RequestClassification.job_offer, Sentiment.positive, "Draft", true, AiProviderStatus.not_configured),
            new EmailDeliveryResult(true, EmailDeliveryStatus.sent, "message-id", null));

        var metrics = await service.GetMetricsAsync();

        Assert.Equal(1, metrics.AcceptedRequests);
        Assert.Equal(1, metrics.AiFallbacks);
        Assert.Equal(1, metrics.EmailSuccesses);
        Assert.Equal(1, metrics.Classifications["job_offer"]);
        Assert.Equal(1, metrics.Sentiments["positive"]);
    }

    [Fact]
    public async Task GetMetricsAsync_returns_aggregate_shape_without_personal_contact_data()
    {
        var repository = new InMemoryMetricsRepository
        {
            Snapshot = new MetricsSnapshot
            {
                AcceptedRequests = 3,
                ValidationFailures = 1,
                RateLimitedRequests = 2,
                AiFallbacks = 1,
                EmailSuccesses = 2,
                EmailFailures = 1,
                Classifications = new Dictionary<RequestClassification, long> { [RequestClassification.question] = 3 },
                Sentiments = new Dictionary<Sentiment, long> { [Sentiment.neutral] = 3 },
                LastUpdatedUtc = DateTimeOffset.UtcNow
            }
        };

        var service = new MetricsService(repository);

        var metrics = await service.GetMetricsAsync();

        Assert.Equal(3, metrics.AcceptedRequests);
        Assert.Equal(1, metrics.ValidationFailures);
        Assert.DoesNotContain(metrics.GetType().GetProperties(), property =>
            property.Name.Contains("Name", StringComparison.OrdinalIgnoreCase) ||
            property.Name.Contains("Phone", StringComparison.OrdinalIgnoreCase) ||
            property.Name.Equals("Email", StringComparison.OrdinalIgnoreCase) ||
            property.Name.Contains("EmailAddress", StringComparison.OrdinalIgnoreCase) ||
            property.Name.Contains("Comment", StringComparison.OrdinalIgnoreCase));
    }

    private sealed class InMemoryMetricsRepository : IMetricsRepository
    {
        public MetricsSnapshot Snapshot { get; set; } = new();

        public Task<MetricsSnapshot> LoadAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Snapshot);
        }

        public Task SaveAsync(MetricsSnapshot snapshot, CancellationToken cancellationToken = default)
        {
            Snapshot = snapshot;
            return Task.CompletedTask;
        }
    }
}
