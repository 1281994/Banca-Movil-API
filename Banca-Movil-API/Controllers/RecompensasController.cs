using Banca_Movil_API.Application.Recompensas;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Banca_Movil_API.Controllers;

[ApiController]
[Route("api/recompensas")]
public sealed class RecompensasController : ControllerBase
{
    private readonly IMediator _mediator;

    public RecompensasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("productos")]
    public async Task<ActionResult<RecompensasProductosResponseDto>> GetProductos(
        [FromQuery] GetRecompensasProductosQuery query,
        CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(query, cancellationToken);
        return Ok(response);
    }

    [HttpGet("categorias")]
    public async Task<ActionResult<RecompensasCategoriasResponseDto>> GetCategorias(
        [FromQuery] bool forceRefresh = false,
        CancellationToken cancellationToken = default)
    {
        var response = await _mediator.Send(
            new GetRecompensasCategoriasQuery { ForceRefresh = forceRefresh },
            cancellationToken);
        return Ok(response);
    }

    [HttpPost("sincronizar")]
    public async Task<ActionResult<RecompensasSyncResponseDto>> Sincronizar(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new SyncRecompensasCatalogoCommand(), cancellationToken);
        return Ok(response);
    }
}
