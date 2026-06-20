using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Application.Common.Dtos;
using DeveloperLandingBackend.Application.Contacts.Dtos;
using DeveloperLandingBackend.Application.Contacts.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperLandingBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ContactController : ControllerBase
{
    private readonly IContactService _contactService;

    public ContactController(IContactService contactService)
    {
        _contactService = contactService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ContactResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SubmitAsync([FromBody] ContactRequestDto request, CancellationToken cancellationToken)
    {
        var identity = ResolveRequestIdentity();
        var result = await _contactService.SubmitAsync(request, identity, cancellationToken);

        return result.Status switch
        {
            ContactWorkflowStatus.Accepted => Ok(result.Response),
            ContactWorkflowStatus.ValidationFailed => BadRequest(new ValidationProblemResponseDto(result.Message, result.ValidationErrors ?? new Dictionary<string, string[]>())),
            ContactWorkflowStatus.RateLimited => StatusCode(StatusCodes.Status429TooManyRequests, new ErrorResponseDto(result.Message)),
            ContactWorkflowStatus.EmailDeliveryFailed => StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponseDto(result.Message)),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponseDto("An unexpected error occurred."))
        };
    }

    private string ResolveRequestIdentity()
    {
        var forwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(forwardedFor))
        {
            return forwardedFor.Split(',')[0].Trim();
        }

        return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
