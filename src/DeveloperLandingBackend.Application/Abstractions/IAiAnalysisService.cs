using DeveloperLandingBackend.Domain.Contacts;

namespace DeveloperLandingBackend.Application.Abstractions;

public interface IAiAnalysisService
{
    Task<AiAnalysisResult> AnalyzeAsync(ContactRequest request, CancellationToken cancellationToken = default);
}
