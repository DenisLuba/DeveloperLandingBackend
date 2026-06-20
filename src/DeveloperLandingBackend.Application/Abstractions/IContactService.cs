using DeveloperLandingBackend.Application.Contacts.Dtos;
using DeveloperLandingBackend.Application.Contacts.Services;

namespace DeveloperLandingBackend.Application.Abstractions;

public interface IContactService
{
    Task<ContactWorkflowResult> SubmitAsync(ContactRequestDto request, string requestIdentity, CancellationToken cancellationToken = default);
}
