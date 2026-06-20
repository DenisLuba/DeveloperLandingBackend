namespace DeveloperLandingBackend.Domain.Contacts;

public enum EmailDeliveryStatus
{
    sent,
    configuration_missing,
    smtp_error,
    unexpected_error
}
