namespace DeveloperLandingBackend.Domain.Contacts;

public enum AiProviderStatus
{
    completed,
    not_configured,
    timeout,
    provider_error,
    parse_error,
    quota_error
}
