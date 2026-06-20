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
            return Fallback(AiProviderStatus.not_configured);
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
                return Fallback(AiProviderStatus.quota_error);
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("OpenAI provider returned HTTP {StatusCode}", response.StatusCode);
                return Fallback(AiProviderStatus.provider_error);
            }

            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            return Parse(body);
        }
        catch (TaskCanceledException)
        {
            return Fallback(AiProviderStatus.timeout);
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(exception, "OpenAI response could not be parsed");
            return Fallback(AiProviderStatus.parse_error);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "OpenAI provider call failed");
            return Fallback(AiProviderStatus.provider_error);
        }
    }

    private AiAnalysisResult Parse(string responseBody)
    {
        using var root = JsonDocument.Parse(responseBody);
        var content = root.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        if (string.IsNullOrWhiteSpace(content))
        {
            return Fallback(AiProviderStatus.parse_error);
        }

        using var analysisDocument = JsonDocument.Parse(content);
        var analysis = analysisDocument.RootElement;

        var classificationText = analysis.GetProperty("classification").GetString();
        var sentimentText = analysis.GetProperty("sentiment").GetString();
        var draftResponse = analysis.GetProperty("draftResponse").GetString();

        if (!Enum.TryParse<RequestClassification>(classificationText, out var classification) ||
            !Enum.TryParse<Sentiment>(sentimentText, out var sentiment) ||
            string.IsNullOrWhiteSpace(draftResponse))
        {
            return Fallback(AiProviderStatus.parse_error);
        }

        return new AiAnalysisResult(classification, sentiment, draftResponse, false, AiProviderStatus.completed);
    }

    private int GetTimeoutSeconds()
    {
        return int.TryParse(_configuration["OpenAI:TimeoutSeconds"], out var seconds) ? Math.Max(1, seconds) : 10;
    }

    private static AiAnalysisResult Fallback(AiProviderStatus status)
    {
        return new AiAnalysisResult(
            RequestClassification.other,
            Sentiment.neutral,
            FallbackDraft,
            true,
            status);
    }
}
