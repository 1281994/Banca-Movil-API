using Banca_Movil_API.Application.Database;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Banca_Movil_API.Controllers;

[ApiController]
[Route("api/db")]
public sealed class DatabaseController : ControllerBase
{
    private readonly IMediator _mediator;

    public DatabaseController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("health")]
    public async Task<ActionResult<DbHealthResponseDto>> Health(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetDbHealthQuery(), cancellationToken);
        return Ok(response);
    }

    [HttpGet("tables")]
    public async Task<ActionResult<DbTablesResponseDto>> Tables(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetDbTablesQuery(), cancellationToken);
        return Ok(response);
    }
}

