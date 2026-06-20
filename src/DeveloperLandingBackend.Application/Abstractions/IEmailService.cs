using DeveloperLandingBackend.Domain.Contacts;

namespace DeveloperLandingBackend.Application.Abstractions;

public interface IEmailService
{
    Task<EmailDeliveryResult> SendContactNotificationAsync(
        ContactRequest request,
        AiAnalysisResult analysis,
        CancellationToken cancellationToken = default);
}
