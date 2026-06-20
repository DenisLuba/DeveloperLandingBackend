using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Domain.Contacts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DeveloperLandingBackend.Infrastructure.Ai;

public sealed class OpenAiAnalysisService : IAiAnalysisService
{
    private const string FallbackDraft = "Thank you for reaching out. I will review your message and respond soon.";

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OpenAiAnalysisService> _logger;

    public OpenAiAnalysisService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenAiAnalysisService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<AiAnalysisResult> AnalyzeAsync(ContactRequest request, CancellationToken cancellationToken = default)
    {
        var apiKey = _configuration["OpenAI:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return CreateFallback(AiProviderStatus.not_configured);
        }

        try
        {
            _httpClient.Timeout = TimeSpan.FromSeconds(GetTimeoutSeconds());
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var endpoint = _configuration["OpenAI:Endpoint"] ?? "https://api.openai.com/v1/chat/completions";
            var payload = new
            {
                model = _configuration["OpenAI:Model"] ?? "gpt-4o-mini",
                messages = new[]
                {
                    new { role = "system", content = "You analyze contact requests and return only valid JSON." },
                    new { role = "user", content = OpenAiPromptBuilder.Build(request) }
                },
                temperature = 0.2
            };

            using var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync(endpoint, content, cancellationToken);

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                return CreateFallback(AiProviderStatus.quota_error);
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("OpenAI provider returned HTTP {StatusCode}", response.StatusCode);
                return CreateFallback(AiProviderStatus.provider_error);
            }

            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            return Parse(body);
        }
        catch (TaskCanceledException)
        {
            return CreateFallback(AiProviderStatus.timeout);
        }
        catch (JsonException)
        {
            return CreateFallback(AiProviderStatus.parse_error);
        }
        catch (Exception)
        {
            return CreateFallback(AiProviderStatus.provider_error);
        }
    }

    private AiAnalysisResult Parse(string responseBody)
    {
        using var root = JsonDocument.Parse(responseBody);
        if (!TryGetChatContent(root.RootElement, out var content))
        {
            return CreateFallback(AiProviderStatus.parse_error);
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            return CreateFallback(AiProviderStatus.parse_error);
        }

        using var analysisDocument = JsonDocument.Parse(TrimJsonFence(content));
        var analysis = analysisDocument.RootElement;

        if (!TryGetString(analysis, "classification", out var classificationText) ||
            !TryGetString(analysis, "sentiment", out var sentimentText) ||
            !TryGetString(analysis, "draftResponse", out var draftResponse))
        {
            return CreateFallback(AiProviderStatus.parse_error);
        }

        if (!Enum.TryParse<RequestClassification>(classificationText, ignoreCase: true, out var classification) ||
            !Enum.TryParse<Sentiment>(sentimentText, ignoreCase: true, out var sentiment) ||
            string.IsNullOrWhiteSpace(draftResponse))
        {
            return CreateFallback(AiProviderStatus.parse_error);
        }

        return new AiAnalysisResult(classification, sentiment, draftResponse, false, AiProviderStatus.completed);
    }

    private static bool TryGetChatContent(JsonElement root, out string? content)
    {
        content = null;

        if (!root.TryGetProperty("choices", out var choices) ||
            choices.ValueKind != JsonValueKind.Array ||
            choices.GetArrayLength() == 0)
        {
            return false;
        }

        var firstChoice = choices[0];
        if (!firstChoice.TryGetProperty("message", out var message) ||
            !message.TryGetProperty("content", out var contentElement) ||
            contentElement.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        content = contentElement.GetString();
        return true;
    }

    private static bool TryGetString(JsonElement root, string propertyName, out string? value)
    {
        value = null;

        if (!root.TryGetProperty(propertyName, out var property) ||
            property.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        value = property.GetString();
        return true;
    }

    private static string TrimJsonFence(string content)
    {
        var trimmed = content.Trim();

        if (!trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            return trimmed;
        }

        var firstLineEnd = trimmed.IndexOf('\n');
        var lastFenceStart = trimmed.LastIndexOf("```", StringComparison.Ordinal);

        if (firstLineEnd < 0 || lastFenceStart <= firstLineEnd)
        {
            return trimmed;
        }

        return trimmed[(firstLineEnd + 1)..lastFenceStart].Trim();
    }

    private int GetTimeoutSeconds()
    {
        return int.TryParse(_configuration["OpenAI:TimeoutSeconds"], out var seconds) ? Math.Max(1, seconds) : 10;
    }

    private AiAnalysisResult CreateFallback(AiProviderStatus status)
    {
        _logger.LogWarning("OpenAI fallback selected with provider status {ProviderStatus}", status);

        return new AiAnalysisResult(
            RequestClassification.other,
            Sentiment.neutral,
            FallbackDraft,
            true,
            status);
    }
}
