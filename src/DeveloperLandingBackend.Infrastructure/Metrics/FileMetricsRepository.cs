using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Domain.Metrics;
using DeveloperLandingBackend.Infrastructure.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DeveloperLandingBackend.Infrastructure.Metrics;

public sealed class FileMetricsRepository : IMetricsRepository
{
    private readonly IConfiguration _configuration;
    private readonly JsonFileStore<MetricsSnapshot> _store;

    public FileMetricsRepository(IConfiguration configuration, ILogger<FileMetricsRepository> logger)
    {
        _configuration = configuration;
        _store = new JsonFileStore<MetricsSnapshot>(logger);
    }

    public Task<MetricsSnapshot> LoadAsync(CancellationToken cancellationToken = default)
    {
        return _store.LoadAsync(GetPath(), cancellationToken);
    }

    public Task SaveAsync(MetricsSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        return _store.SaveAsync(GetPath(), snapshot, cancellationToken);
    }

    private string GetPath()
    {
        return _configuration["Storage:MetricsPath"] ?? "data/metrics.json";
    }
}
