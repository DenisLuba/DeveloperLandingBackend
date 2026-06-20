namespace DeveloperLandingBackend.Application.Contacts.Dtos;

public sealed record ContactRequestDto(
    string? Name,
    string? Phone,
    string? Email,
    string? Comment);
