using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Common.Dtos;
using DeveloperLandingBackend.Application.Contacts.Dtos;
using DeveloperLandingBackend.Domain.Contacts;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace DeveloperLandingBackend.Application.Contacts.Services;

public sealed class ContactService : IContactService
{
    private readonly IValidator<ContactRequestDto> _validator;
    private readonly IRateLimitService _rateLimitService;
    private readonly IAiAnalysisService _aiAnalysisService;
    private readonly IEmailService _emailService;
    private readonly IMetricsService _metricsService;
    private readonly ILogger<ContactService> _logger;

    public ContactService(
        IValidator<ContactRequestDto> validator,
        IRateLimitService rateLimitService,
        IAiAnalysisService aiAnalysisService,
        IEmailService emailService,
        IMetricsService metricsService,
        ILogger<ContactService> logger)
    {
        _validator = validator;
        _rateLimitService = rateLimitService;
        _aiAnalysisService = aiAnalysisService;
        _emailService = emailService;
        _metricsService = metricsService;
        _logger = logger;
    }

    public async Task<ContactWorkflowResult> SubmitAsync(ContactRequestDto request, string requestIdentity, CancellationToken cancellationToken = default)
    {
        var validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            await _metricsService.RecordValidationFailureAsync(cancellationToken);
            _logger.LogInformation("Contact request validation failed for identity {RequestIdentity}", requestIdentity);

            var errors = validation.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            return new ContactWorkflowResult(
                ContactWorkflowStatus.ValidationFailed,
                null,
                errors,
                "Contact request failed validation.");
        }

        var rateLimit = await _rateLimitService.CheckAsync(requestIdentity, cancellationToken);
        if (!rateLimit.IsAllowed)
        {
            await _metricsService.RecordRateLimitedAsync(cancellationToken);
            _logger.LogInformation("Contact request rate-limited for identity {RequestIdentity}", requestIdentity);

            return new ContactWorkflowResult(
                ContactWorkflowStatus.RateLimited,
                null,
                null,
                "Too many contact requests. Please try again later.");
        }

        var contact = request.ToDomain(requestIdentity, DateTimeOffset.UtcNow);
        var analysis = await _aiAnalysisService.AnalyzeAsync(contact, cancellationToken);

        if (analysis.UsedFallback)
        {
            _logger.LogInformation("AI fallback used for contact request with provider status {ProviderStatus}", analysis.ProviderStatus);
        }

        var emailDelivery = await _emailService.SendContactNotificationAsync(contact, analysis, cancellationToken);
        _logger.LogInformation("Contact email delivery completed with status {EmailStatus}", emailDelivery.Status);

        await _metricsService.RecordAcceptedAsync(analysis, emailDelivery, cancellationToken);
        _logger.LogInformation("Contact metrics updated for request classification {Classification} and sentiment {Sentiment}", analysis.Classification, analysis.Sentiment);

        if (!emailDelivery.Success)
        {
            return new ContactWorkflowResult(
                ContactWorkflowStatus.EmailDeliveryFailed,
                null,
                null,
                "Contact request could not be delivered.");
        }

        var response = new ContactResponseDto(
            "accepted",
            "Contact request accepted.",
            analysis.Classification,
            analysis.Sentiment,
            analysis.DraftResponse,
            analysis.UsedFallback);

        _logger.LogInformation("Contact request accepted for identity {RequestIdentity}", requestIdentity);

        return new ContactWorkflowResult(ContactWorkflowStatus.Accepted, response, null, response.Message);
    }
}
