namespace DeveloperLandingBackend.Domain.Contacts;

public sealed record ContactRequest(
    string Name,
    string Phone,
    string Email,
    string Comment,
    DateTimeOffset ReceivedAtUtc,
    string RequestIdentity);
