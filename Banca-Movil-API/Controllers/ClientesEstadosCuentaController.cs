using Banca_Movil_API.Application.Clientes.EstadosCuenta;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Banca_Movil_API.Controllers;

[ApiController]
[Route("api/clientes/estados-cuenta")]
public sealed class ClientesEstadosCuentaController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientesEstadosCuentaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<ClientesEstadosCuentaResponseDto>> Get([FromQuery] GetClientesEstadosCuentaQuery query, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(query, cancellationToken);
        return Ok(response);
    }

    [HttpGet("filtros")]
    public async Task<ActionResult<ClientesEstadosCuentaFiltrosResponseDto>> GetFiltros(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetClientesEstadosCuentaFiltrosQuery(), cancellationToken);
        return Ok(response);
    }

    [HttpGet("cliente")]
    public async Task<ActionResult<ClienteEstadoCuentaDetalleResponseDto>> GetCliente([FromQuery] int? codcliente, [FromQuery] string? cedula, CancellationToken cancellationToken)
    {
        if (!codcliente.HasValue || string.IsNullOrWhiteSpace(cedula))
        {
            return BadRequest(new { error = "Debes enviar ambos parámetros: 'codcliente' y 'cedula'." });
        }

        var response = await _mediator.Send(new GetClienteEstadoCuentaQuery
        {
            Codcliente = codcliente.Value,
            Cedula = cedula.Trim()
        }, cancellationToken);

        if (response.Codcliente == 0)
        {
            return NotFound();
        }

        return Ok(response);
    }
}

