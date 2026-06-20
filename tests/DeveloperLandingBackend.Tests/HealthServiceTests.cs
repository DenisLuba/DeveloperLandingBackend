using DeveloperLandingBackend.Application.Health;
using Microsoft.Extensions.Configuration;

namespace DeveloperLandingBackend.Tests;

public sealed class HealthServiceTests
{
    [Fact]
    public async Task GetHealthAsync_reports_healthy_when_storage_email_and_ai_are_ready()
    {
        using var temp = new TempDirectory();
        var service = new HealthService(CreateConfiguration(temp.Path, emailConfigured: true, aiConfigured: true));

        var health = await service.GetHealthAsync();

        Assert.Equal("healthy", health.Status);
        Assert.Equal("ready", health.MetricsStorage);
        Assert.Equal("ready", health.RateLimitStorage);
        Assert.True(health.EmailConfigured);
        Assert.True(health.AiConfigured);
        Assert.True(health.FallbackAvailable);
    }

    [Fact]
    public async Task GetHealthAsync_reports_degraded_when_email_or_ai_is_missing_but_storage_is_ready()
    {
        using var temp = new TempDirectory();
        var service = new HealthService(CreateConfiguration(temp.Path, emailConfigured: false, aiConfigured: false));

        var health = await service.GetHealthAsync();

        Assert.Equal("degraded", health.Status);
        Assert.Equal("ready", health.MetricsStorage);
        Assert.Equal("ready", health.RateLimitStorage);
        Assert.False(health.EmailConfigured);
        Assert.False(health.AiConfigured);
        Assert.True(health.FallbackAvailable);
    }

    [Fact]
    public async Task GetHealthAsync_reports_unhealthy_when_storage_paths_are_missing()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Email:Host"] = "smtp.example.com",
                ["Email:From"] = "landing@example.com",
                ["Email:To"] = "developer@example.com",
                ["OpenAI:ApiKey"] = "test-key"
            })
            .Build();

        var service = new HealthService(configuration);

        var health = await service.GetHealthAsync();

        Assert.Equal("unhealthy", health.Status);
        Assert.Equal("missing_path", health.MetricsStorage);
        Assert.Equal("missing_path", health.RateLimitStorage);
    }

    private static IConfiguration CreateConfiguration(string directory, bool emailConfigured, bool aiConfigured)
    {
        var values = new Dictionary<string, string?>
        {
            ["Storage:MetricsPath"] = Path.Combine(directory, "metrics.json"),
            ["Storage:RateLimitPath"] = Path.Combine(directory, "rate-limit.json"),
            ["OpenAI:ApiKey"] = aiConfigured ? "test-key" : ""
        };

        if (emailConfigured)
        {
            values["Email:Host"] = "smtp.example.com";
            values["Email:From"] = "landing@example.com";
            values["Email:To"] = "developer@example.com";
        }

        return new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();
    }

    private sealed class TempDirectory : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        public TempDirectory()
        {
            Directory.CreateDirectory(Path);
        }

        public void Dispose()
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
    }
}
