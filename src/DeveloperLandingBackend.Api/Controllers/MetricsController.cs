using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Metrics.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperLandingBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MetricsController : ControllerBase
{
    private readonly IMetricsService _metricsService;

    public MetricsController(IMetricsService metricsService)
    {
        _metricsService = metricsService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(MetricsResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<MetricsResponseDto>> GetAsync(CancellationToken cancellationToken)
    {
        var metrics = await _metricsService.GetMetricsAsync(cancellationToken);
        return Ok(metrics);
    }
}
