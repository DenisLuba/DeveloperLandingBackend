using DeveloperLandingBackend.Application.Health.Dtos;

namespace DeveloperLandingBackend.Application.Abstractions;

public interface IHealthService
{
    Task<HealthResponseDto> GetHealthAsync(CancellationToken cancellationToken = default);
}
