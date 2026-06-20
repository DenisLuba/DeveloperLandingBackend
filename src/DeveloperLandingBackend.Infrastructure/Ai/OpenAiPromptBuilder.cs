using DeveloperLandingBackend.Domain.Contacts;

namespace DeveloperLandingBackend.Infrastructure.Ai;

public static class OpenAiPromptBuilder
{
    public static string Build(ContactRequest request)
    {
        return $$"""
        Classify this landing-page contact request.

        Return only compact JSON with these fields:
        - classification: one of job_offer, project_request, question, spam, other
        - sentiment: one of positive, neutral, negative
        - draftResponse: a short professional response draft, maximum two sentences

        Contact:
        Name: {{request.Name}}
        Phone: {{request.Phone}}
        Email: {{request.Email}}
        Comment: {{request.Comment}}
        """;
    }
}
