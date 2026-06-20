using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Common.Options;
using DeveloperLandingBackend.Application.Contacts.Services;
using DeveloperLandingBackend.Domain.RateLimiting;
using Microsoft.Extensions.Options;

namespace DeveloperLandingBackend.Tests;

public sealed class RateLimitServiceTests
{
    [Fact]
    public async Task CheckAsync_allows_request_below_limit()
    {
        var repository = new InMemoryRateLimitRepository();
        var service = CreateService(repository, maxRequests: 2);

        var decision = await service.CheckAsync("127.0.0.1");

        Assert.True(decision.IsAllowed);
    }

    [Fact]
    public async Task CheckAsync_rejects_request_at_limit()
    {
        var repository = new InMemoryRateLimitRepository();
        var service = CreateService(repository, maxRequests: 1);

        await service.CheckAsync("127.0.0.1");
        var decision = await service.CheckAsync("127.0.0.1");

        Assert.False(decision.IsAllowed);
        Assert.NotNull(decision.RetryAfterUtc);
    }

    [Fact]
    public async Task CheckAsync_resets_after_window()
    {
        var repository = new InMemoryRateLimitRepository();
        repository.Records.Add(new RateLimitRecord
        {
            Identity = "127.0.0.1",
            Attempts = [DateTimeOffset.UtcNow.AddMinutes(-30)]
        });

        var service = CreateService(repository, maxRequests: 1, windowMinutes: 10);

        var decision = await service.CheckAsync("127.0.0.1");

        Assert.True(decision.IsAllowed);
    }

    private static RateLimitService CreateService(InMemoryRateLimitRepository repository, int maxRequests, int windowMinutes = 10)
    {
        return new RateLimitService(
            repository,
            Options.Create(new RateLimitSettings { MaxRequests = maxRequests, WindowMinutes = windowMinutes }));
    }

    private sealed class InMemoryRateLimitRepository : IRateLimitRepository
    {
        public List<RateLimitRecord> Records { get; } = [];

        public Task<IReadOnlyCollection<RateLimitRecord>> LoadAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyCollection<RateLimitRecord>>(Records);
        }

        public Task SaveAsync(IReadOnlyCollection<RateLimitRecord> records, CancellationToken cancellationToken = default)
        {
            Records.Clear();
            Records.AddRange(records);
            return Task.CompletedTask;
        }
    }
}
