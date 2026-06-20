using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Contacts.Dtos;
using DeveloperLandingBackend.Application.Contacts.Services;
using DeveloperLandingBackend.Application.Metrics.Dtos;
using DeveloperLandingBackend.Application.RateLimiting;
using DeveloperLandingBackend.Domain.Contacts;
using FluentValidation;
using Microsoft.Extensions.Logging.Abstractions;

namespace DeveloperLandingBackend.Tests;

public sealed class ContactServiceTests
{
    [Fact]
    public async Task SubmitAsync_processes_valid_request_in_required_order()
    {
        var calls = new List<string>();
        var service = CreateService(
            calls,
            rateLimitDecision: new RateLimitDecision(true, null),
            emailResult: new EmailDeliveryResult(true, EmailDeliveryStatus.sent, "message-id", null));

        var result = await service.SubmitAsync(ValidRequest(), "identity-1");

        Assert.Equal(ContactWorkflowStatus.Accepted, result.Status);
        Assert.Equal(["rate-limit", "ai", "email", "metrics-accepted"], calls);
        Assert.NotNull(result.Response);
        Assert.Equal(RequestClassification.project_request, result.Response.Classification);
    }

    [Fact]
    public async Task SubmitAsync_stops_before_downstream_processing_when_validation_fails()
    {
        var calls = new List<string>();
        var service = CreateService(
            calls,
            rateLimitDecision: new RateLimitDecision(true, null),
            emailResult: new EmailDeliveryResult(true, EmailDeliveryStatus.sent, "message-id", null));

        var result = await service.SubmitAsync(new ContactRequestDto("I", "bad", "bad", "short"), "identity-1");

        Assert.Equal(ContactWorkflowStatus.ValidationFailed, result.Status);
        Assert.Equal(["metrics-validation"], calls);
    }

    [Fact]
    public async Task SubmitAsync_stops_before_ai_when_rate_limited()
    {
        var calls = new List<string>();
        var service = CreateService(
            calls,
            rateLimitDecision: new RateLimitDecision(false, DateTimeOffset.UtcNow.AddMinutes(10)),
            emailResult: new EmailDeliveryResult(true, EmailDeliveryStatus.sent, "message-id", null));

        var result = await service.SubmitAsync(ValidRequest(), "identity-1");

        Assert.Equal(ContactWorkflowStatus.RateLimited, result.Status);
        Assert.Equal(["rate-limit", "metrics-rate-limit"], calls);
    }

    [Fact]
    public async Task SubmitAsync_maps_email_failure_to_server_error_status()
    {
        var calls = new List<string>();
        var service = CreateService(
            calls,
            rateLimitDecision: new RateLimitDecision(true, null),
            emailResult: new EmailDeliveryResult(false, EmailDeliveryStatus.smtp_error, null, "smtp_error"));

        var result = await service.SubmitAsync(ValidRequest(), "identity-1");

        Assert.Equal(ContactWorkflowStatus.EmailDeliveryFailed, result.Status);
        Assert.Equal(["rate-limit", "ai", "email", "metrics-accepted"], calls);
    }

    private static ContactService CreateService(
        List<string> calls,
        RateLimitDecision rateLimitDecision,
        EmailDeliveryResult emailResult)
    {
        return new ContactService(
            new DeveloperLandingBackend.Application.Contacts.Validators.ContactRequestDtoValidator(),
            new StubRateLimitService(calls, rateLimitDecision),
            new StubAiAnalysisService(calls),
            new StubEmailService(calls, emailResult),
            new StubMetricsService(calls),
            NullLogger<ContactService>.Instance);
    }

    private static ContactRequestDto ValidRequest()
    {
        return new ContactRequestDto(
            "Ivan Petrov",
            "+7 999 123-45-67",
            "ivan@example.com",
            "I would like to discuss a backend project.");
    }

    private sealed class StubRateLimitService : IRateLimitService
    {
        private readonly List<string> _calls;
        private readonly RateLimitDecision _decision;

        public StubRateLimitService(List<string> calls, RateLimitDecision decision)
        {
            _calls = calls;
            _decision = decision;
        }

        public Task<RateLimitDecision> CheckAsync(string requestIdentity, CancellationToken cancellationToken = default)
        {
            _calls.Add("rate-limit");
            return Task.FromResult(_decision);
        }
    }

    private sealed class StubAiAnalysisService : IAiAnalysisService
    {
        private readonly List<string> _calls;

        public StubAiAnalysisService(List<string> calls)
        {
            _calls = calls;
        }

        public Task<AiAnalysisResult> AnalyzeAsync(ContactRequest request, CancellationToken cancellationToken = default)
        {
            _calls.Add("ai");
            return Task.FromResult(new AiAnalysisResult(
                RequestClassification.project_request,
                Sentiment.positive,
                "Thanks for the project details. I will review them and reply soon.",
                false,
                AiProviderStatus.completed));
        }
    }

    private sealed class StubEmailService : IEmailService
    {
        private readonly List<string> _calls;
        private readonly EmailDeliveryResult _result;

        public StubEmailService(List<string> calls, EmailDeliveryResult result)
        {
            _calls = calls;
            _result = result;
        }

        public Task<EmailDeliveryResult> SendContactNotificationAsync(ContactRequest request, AiAnalysisResult analysis, CancellationToken cancellationToken = default)
        {
            _calls.Add("email");
            return Task.FromResult(_result);
        }
    }

    private sealed class StubMetricsService : IMetricsService
    {
        private readonly List<string> _calls;

        public StubMetricsService(List<string> calls)
        {
            _calls = calls;
        }

        public Task RecordValidationFailureAsync(CancellationToken cancellationToken = default)
        {
            _calls.Add("metrics-validation");
            return Task.CompletedTask;
        }

        public Task RecordRateLimitedAsync(CancellationToken cancellationToken = default)
        {
            _calls.Add("metrics-rate-limit");
            return Task.CompletedTask;
        }

        public Task RecordAcceptedAsync(AiAnalysisResult analysis, EmailDeliveryResult emailDelivery, CancellationToken cancellationToken = default)
        {
            _calls.Add("metrics-accepted");
            return Task.CompletedTask;
        }

        public Task RecordAiFallbackAsync(CancellationToken cancellationToken = default)
        {
            _calls.Add("metrics-ai-fallback");
            return Task.CompletedTask;
        }

        public Task RecordEmailOutcomeAsync(EmailDeliveryResult emailDelivery, CancellationToken cancellationToken = default)
        {
            _calls.Add("metrics-email");
            return Task.CompletedTask;
        }

        public Task<DeveloperLandingBackend.Domain.Metrics.MetricsSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new DeveloperLandingBackend.Domain.Metrics.MetricsSnapshot());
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
