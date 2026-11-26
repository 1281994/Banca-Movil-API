using Banca_Movil_API.Application.Health;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Banca_Movil_API.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    private readonly IMediator _mediator;

    public HealthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<HealthResponseDto>> Get(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetHealthQuery(), cancellationToken);
        return Ok(response);
    }
}

