using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Domain.RateLimiting;
using DeveloperLandingBackend.Infrastructure.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DeveloperLandingBackend.Infrastructure.RateLimiting;

public sealed class FileRateLimitRepository : IRateLimitRepository
{
    private readonly IConfiguration _configuration;
    private readonly JsonFileStore<List<RateLimitRecord>> _store;

    public FileRateLimitRepository(IConfiguration configuration, ILogger<FileRateLimitRepository> logger)
    {
        _configuration = configuration;
        _store = new JsonFileStore<List<RateLimitRecord>>(logger);
    }

    public async Task<IReadOnlyCollection<RateLimitRecord>> LoadAsync(CancellationToken cancellationToken = default)
    {
        return await _store.LoadAsync(GetPath(), cancellationToken);
    }

    public Task SaveAsync(IReadOnlyCollection<RateLimitRecord> records, CancellationToken cancellationToken = default)
    {
        return _store.SaveAsync(GetPath(), records.ToList(), cancellationToken);
    }

    private string GetPath()
    {
        return _configuration["Storage:RateLimitPath"] ?? "data/rate-limit.json";
    }
}
