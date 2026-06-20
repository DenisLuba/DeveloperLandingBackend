using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Contacts.Dtos;
using DeveloperLandingBackend.Application.Contacts.Services;
using DeveloperLandingBackend.Application.Metrics.Dtos;
using DeveloperLandingBackend.Application.RateLimiting;
using DeveloperLandingBackend.Domain.Contacts;
using DeveloperLandingBackend.Domain.Metrics;
using Microsoft.Extensions.Logging.Abstractions;

namespace DeveloperLandingBackend.Tests;

public sealed class ContactAiFallbackWorkflowTests
{
    [Fact]
    public async Task SubmitAsync_continues_through_email_and_metrics_when_ai_fallback_is_used()
    {
        var metrics = new CapturingMetricsService();
        var email = new CapturingEmailService();
        var service = new ContactService(
            new DeveloperLandingBackend.Application.Contacts.Validators.ContactRequestDtoValidator(),
            new AllowingRateLimitService(),
            new FallbackAiAnalysisService(),
            email,
            metrics,
            NullLogger<ContactService>.Instance);

        var result = await service.SubmitAsync(
            new ContactRequestDto("Ivan Petrov", "+7 999 123-45-67", "ivan@example.com", "I would like to discuss a backend project."),
            "identity-1");

        Assert.Equal(ContactWorkflowStatus.Accepted, result.Status);
        Assert.NotNull(result.Response);
        Assert.True(result.Response.UsedAiFallback);
        Assert.Equal(RequestClassification.other, result.Response.Classification);
        Assert.Equal(Sentiment.neutral, result.Response.Sentiment);
        Assert.True(email.WasCalled);
        Assert.True(metrics.RecordAcceptedWasCalled);
        Assert.NotNull(metrics.RecordedAnalysis);
        Assert.True(metrics.RecordedAnalysis.UsedFallback);
    }

    private sealed class AllowingRateLimitService : IRateLimitService
    {
        public Task<RateLimitDecision> CheckAsync(string requestIdentity, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new RateLimitDecision(true, null));
        }
    }

    private sealed class FallbackAiAnalysisService : IAiAnalysisService
    {
        public Task<AiAnalysisResult> AnalyzeAsync(ContactRequest request, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new AiAnalysisResult(
                RequestClassification.other,
                Sentiment.neutral,
                "Thank you for reaching out. I will review your message and respond soon.",
                true,
                AiProviderStatus.provider_error));
        }
    }

    private sealed class CapturingEmailService : IEmailService
    {
        public bool WasCalled { get; private set; }

        public Task<EmailDeliveryResult> SendContactNotificationAsync(ContactRequest request, AiAnalysisResult analysis, CancellationToken cancellationToken = default)
        {
            WasCalled = true;
            return Task.FromResult(new EmailDeliveryResult(true, EmailDeliveryStatus.sent, "message-id", null));
        }
    }

    private sealed class CapturingMetricsService : IMetricsService
    {
        public bool RecordAcceptedWasCalled { get; private set; }

        public AiAnalysisResult? RecordedAnalysis { get; private set; }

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
            RecordAcceptedWasCalled = true;
            RecordedAnalysis = analysis;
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
