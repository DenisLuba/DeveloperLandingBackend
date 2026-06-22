using System.Diagnostics;
using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Contacts.Dtos;
using DeveloperLandingBackend.Application.Contacts.Services;
using DeveloperLandingBackend.Application.Metrics.Dtos;
using DeveloperLandingBackend.Application.RateLimiting;
using DeveloperLandingBackend.Domain.Contacts;
using DeveloperLandingBackend.Domain.Metrics;
using Microsoft.Extensions.Logging.Abstractions;

namespace DeveloperLandingBackend.Tests;

public sealed class ContactWorkflowTimingTests
{
    [Fact]
    public async Task SubmitAsync_completes_valid_workflow_within_five_seconds()
    {
        var service = new ContactService(
            new DeveloperLandingBackend.Application.Contacts.Validators.ContactRequestDtoValidator(),
            new AllowingRateLimitService(),
            new StubAiAnalysisService(),
            new StubEmailService(),
            new StubMetricsService(),
            NullLogger<ContactService>.Instance);

        var request = new ContactRequestDto(
            "Ivan Petrov",
            "+7 999 123-45-67",
            "ivan@example.com",
            "I would like to discuss a backend project.");

        var stopwatch = Stopwatch.StartNew();
        var result = await service.SubmitAsync(request, "identity-1");
        stopwatch.Stop();

        Assert.Equal(ContactWorkflowStatus.Accepted, result.Status);
        Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(5), $"Workflow took {stopwatch.Elapsed}.");
    }

    private sealed class AllowingRateLimitService : IRateLimitService
    {
        public Task<RateLimitDecision> CheckAsync(string requestIdentity, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new RateLimitDecision(true, null));
        }
    }

    private sealed class StubAiAnalysisService : IAiAnalysisService
    {
        public Task<AiAnalysisResult> AnalyzeAsync(ContactRequest request, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new AiAnalysisResult(
                RequestClassification.project_request,
                Sentiment.positive,
                "Thanks for reaching out. I will reply soon.",
                false,
                AiProviderStatus.completed));
        }
    }

    private sealed class StubEmailService : IEmailService
    {
        public Task<EmailDeliveryResult> SendContactNotificationAsync(ContactRequest request, AiAnalysisResult analysis, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new EmailDeliveryResult(true, EmailDeliveryStatus.sent, "message-id", null));
        }
    }

    private sealed class StubMetricsService : IMetricsService
    {
        public Task RecordValidationFailureAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task RecordRateLimitedAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task RecordAcceptedAsync(AiAnalysisResult analysis, EmailDeliveryResult emailDelivery, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task RecordAiFallbackAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task RecordEmailOutcomeAsync(EmailDeliveryResult emailDelivery, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task<MetricsSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new MetricsSnapshot());
        }

        public Task<MetricsResponseDto> GetMetricsAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new MetricsResponseDto(
                0,
                0,
                0,
                0,
                0,
                0,
                new Dictionary<string, long>(),
                new Dictionary<string, long>(),
                DateTimeOffset.UtcNow));
        }
    }
}
