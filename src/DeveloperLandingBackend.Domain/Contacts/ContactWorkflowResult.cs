namespace DeveloperLandingBackend.Domain.Contacts;

public sealed record ContactWorkflowResult(
    bool Success,
    string Message,
    AiAnalysisResult? AiAnalysis,
    EmailDeliveryResult? EmailDelivery,
    string? ErrorCategory);
