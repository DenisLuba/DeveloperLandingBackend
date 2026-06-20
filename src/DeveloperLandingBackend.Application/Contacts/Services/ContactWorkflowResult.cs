using DeveloperLandingBackend.Application.Contacts.Dtos;

namespace DeveloperLandingBackend.Application.Contacts.Services;

public sealed record ContactWorkflowResult(
    ContactWorkflowStatus Status,
    ContactResponseDto? Response,
    IReadOnlyDictionary<string, string[]>? ValidationErrors,
    string Message);
