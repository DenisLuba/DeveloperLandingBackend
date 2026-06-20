using DeveloperLandingBackend.Domain.Contacts;

namespace DeveloperLandingBackend.Application.Contacts.Dtos;

public static class ContactDtoMapper
{
    public static ContactRequest ToDomain(this ContactRequestDto dto, string requestIdentity, DateTimeOffset receivedAtUtc)
    {
        return new ContactRequest(
            dto.Name?.Trim() ?? string.Empty,
            dto.Phone?.Trim() ?? string.Empty,
            dto.Email?.Trim() ?? string.Empty,
            dto.Comment?.Trim() ?? string.Empty,
            receivedAtUtc,
            requestIdentity);
    }
}
