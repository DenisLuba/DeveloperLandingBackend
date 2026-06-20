using System.Net;
using DeveloperLandingBackend.Domain.Contacts;
using DeveloperLandingBackend.Infrastructure.Ai;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace DeveloperLandingBackend.Tests;

public sealed class OpenAiAnalysisServiceTests
{
    [Fact]
    public async Task AnalyzeAsync_returns_fallback_when_api_key_is_missing()
    {
        var service = CreateService(new StaticHttpMessageHandler(HttpStatusCode.OK, "{}"), apiKey: "");

        var result = await service.AnalyzeAsync(CreateContact());

        AssertFallback(result, AiProviderStatus.not_configured);
    }

    [Fact]
    public async Task AnalyzeAsync_returns_fallback_on_timeout()
    {
        var service = CreateService(new ThrowingHttpMessageHandler(new TaskCanceledException()), apiKey: "test-key");

        var result = await service.AnalyzeAsync(CreateContact());

        AssertFallback(result, AiProviderStatus.timeout);
    }

    [Fact]
    public async Task AnalyzeAsync_returns_fallback_on_provider_error()
    {
        var service = CreateService(new StaticHttpMessageHandler(HttpStatusCode.InternalServerError, "{}"), apiKey: "test-key");

        var result = await service.AnalyzeAsync(CreateContact());

        AssertFallback(result, AiProviderStatus.provider_error);
    }

    [Fact]
    public async Task AnalyzeAsync_returns_fallback_on_quota_error()
    {
        var service = CreateService(new StaticHttpMessageHandler(HttpStatusCode.TooManyRequests, "{}"), apiKey: "test-key");

        var result = await service.AnalyzeAsync(CreateContact());

        AssertFallback(result, AiProviderStatus.quota_error);
    }

    [Theory]
    [InlineData("{\"choices\":[{\"message\":{\"content\":\"not-json\"}}]}")]
    [InlineData("{\"choices\":[{\"message\":{\"content\":\"{\\\"classification\\\":\\\"other\\\"}\"}}]}")]
    [InlineData("{\"choices\":[{\"message\":{\"content\":\"{\\\"classification\\\":\\\"unsupported\\\",\\\"sentiment\\\":\\\"neutral\\\",\\\"draftResponse\\\":\\\"Thanks.\\\"}\"}}]}")]
    [InlineData("{\"unexpected\":true}")]
    public async Task AnalyzeAsync_returns_fallback_on_parse_error(string responseBody)
    {
        var service = CreateService(new StaticHttpMessageHandler(HttpStatusCode.OK, responseBody), apiKey: "test-key");

        var result = await service.AnalyzeAsync(CreateContact());

        AssertFallback(result, AiProviderStatus.parse_error);
    }

    [Fact]
    public async Task AnalyzeAsync_accepts_valid_provider_response()
    {
        var responseBody = """
        {
          "choices": [
            {
              "message": {
                "content": "{\"classification\":\"question\",\"sentiment\":\"neutral\",\"draftResponse\":\"Thanks for the question. I will reply soon.\"}"
              }
            }
          ]
        }
        """;

        var service = CreateService(new StaticHttpMessageHandler(HttpStatusCode.OK, responseBody), apiKey: "test-key");

        var result = await service.AnalyzeAsync(CreateContact());

        Assert.False(result.UsedFallback);
        Assert.Equal(AiProviderStatus.completed, result.ProviderStatus);
        Assert.Equal(RequestClassification.question, result.Classification);
        Assert.Equal(Sentiment.neutral, result.Sentiment);
    }

    private static OpenAiAnalysisService CreateService(HttpMessageHandler handler, string apiKey)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["OpenAI:ApiKey"] = apiKey,
                ["OpenAI:Model"] = "test-model",
                ["OpenAI:Endpoint"] = "https://example.test/v1/chat/completions",
                ["OpenAI:TimeoutSeconds"] = "1"
            })
            .Build();

        return new OpenAiAnalysisService(new HttpClient(handler), configuration, NullLogger<OpenAiAnalysisService>.Instance);
    }

    private static ContactRequest CreateContact()
    {
        return new ContactRequest(
            "Ivan Petrov",
            "+7 999 123-45-67",
            "ivan@example.com",
            "I would like to discuss a backend project.",
            DateTimeOffset.UtcNow,
            "identity-1");
    }

    private static void AssertFallback(AiAnalysisResult result, AiProviderStatus status)
    {
        Assert.True(result.UsedFallback);
        Assert.Equal(status, result.ProviderStatus);
        Assert.Equal(RequestClassification.other, result.Classification);
        Assert.Equal(Sentiment.neutral, result.Sentiment);
        Assert.False(string.IsNullOrWhiteSpace(result.DraftResponse));
    }

    private sealed class StaticHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _statusCode;
        private readonly string _content;

        public StaticHttpMessageHandler(HttpStatusCode statusCode, string content)
        {
            _statusCode = statusCode;
            _content = content;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_content)
            });
        }
    }

    private sealed class ThrowingHttpMessageHandler : HttpMessageHandler
    {
        private readonly Exception _exception;

        public ThrowingHttpMessageHandler(Exception exception)
        {
            _exception = exception;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            throw _exception;
        }
    }
}
