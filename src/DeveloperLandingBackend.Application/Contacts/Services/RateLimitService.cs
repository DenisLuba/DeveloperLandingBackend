using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Common.Options;
using DeveloperLandingBackend.Application.RateLimiting;
using DeveloperLandingBackend.Domain.RateLimiting;
using Microsoft.Extensions.Options;

namespace DeveloperLandingBackend.Application.Contacts.Services;

public sealed class RateLimitService : IRateLimitService
{
    private readonly IRateLimitRepository _repository;
    private readonly IOptions<RateLimitSettings> _options;

    public RateLimitService(IRateLimitRepository repository, IOptions<RateLimitSettings> options)
    {
        _repository = repository;
        _options = options;
    }

    public async Task<RateLimitDecision> CheckAsync(string requestIdentity, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var settings = _options.Value;
        var window = TimeSpan.FromMinutes(Math.Max(1, settings.WindowMinutes));
        var maxRequests = Math.Max(1, settings.MaxRequests);

        var records = (await _repository.LoadAsync(cancellationToken)).ToList();
        var record = records.FirstOrDefault(item => item.Identity == requestIdentity);

        if (record is null)
        {
            record = new RateLimitRecord { Identity = requestIdentity };
            records.Add(record);
        }

        record.Attempts.RemoveAll(attempt => now - attempt > window);

        if (record.Attempts.Count >= maxRequests)
        {
            record.LastRejectedAtUtc = now;
            await _repository.SaveAsync(records, cancellationToken);

            var oldestAttempt = record.Attempts.OrderBy(attempt => attempt).FirstOrDefault();
            return new RateLimitDecision(false, oldestAttempt == default ? now.Add(window) : oldestAttempt.Add(window));
        }

        record.Attempts.Add(now);
        await _repository.SaveAsync(records, cancellationToken);

        return new RateLimitDecision(true, null);
    }
}
