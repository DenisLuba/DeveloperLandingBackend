namespace DeveloperLandingBackend.Application.Common.Dtos;

public sealed record ValidationProblemResponseDto(
    string Message,
    IReadOnlyDictionary<string, string[]> Errors);
