namespace DeveloperLandingBackend.Domain.Contacts;

public sealed record EmailDeliveryResult(
    bool Success,
    EmailDeliveryStatus Status,
    string? MessageId,
    string? ErrorCategory);
