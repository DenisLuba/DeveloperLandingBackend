namespace DeveloperLandingBackend.Domain.Contacts;

public sealed record AiAnalysisResult(
    RequestClassification Classification,
    Sentiment Sentiment,
    string DraftResponse,
    bool UsedFallback,
    AiProviderStatus ProviderStatus);
