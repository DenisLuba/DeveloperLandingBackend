using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Health.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperLandingBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController : ControllerBase
{
    private readonly IHealthService _healthService;

    public HealthController(IHealthService healthService)
    {
        _healthService = healthService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(HealthResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<HealthResponseDto>> GetAsync(CancellationToken cancellationToken)
    {
        var health = await _healthService.GetHealthAsync(cancellationToken);
        return Ok(health);
    }
}
