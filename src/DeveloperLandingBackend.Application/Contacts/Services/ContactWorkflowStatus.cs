namespace DeveloperLandingBackend.Application.Contacts.Services;

public enum ContactWorkflowStatus
{
    Accepted,
    ValidationFailed,
    RateLimited,
    EmailDeliveryFailed,
    UnexpectedError
}
