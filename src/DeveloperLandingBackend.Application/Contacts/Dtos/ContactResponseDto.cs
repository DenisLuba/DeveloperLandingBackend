using DeveloperLandingBackend.Domain.Contacts;

namespace DeveloperLandingBackend.Application.Contacts.Dtos;

public sealed record ContactResponseDto(
    string Status,
    string Message,
    RequestClassification Classification,
    Sentiment Sentiment,
    string DraftResponse,
    bool UsedAiFallback);
