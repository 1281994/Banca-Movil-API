using Banca_Movil_API.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Banca_Movil_API.Application.Clientes.EstadosCuenta;

public sealed record GetClientesEstadosCuentaFiltrosQuery : IRequest<ClientesEstadosCuentaFiltrosResponseDto>;

public sealed class ClientesEstadosCuentaFiltrosResponseDto
{
    public IReadOnlyList<string> Estado { get; set; } = Array.Empty<string>();

    public IReadOnlyList<string> EstadoCartera { get; set; } = Array.Empty<string>();
}

internal sealed class GetClientesEstadosCuentaFiltrosQueryHandler : IRequestHandler<GetClientesEstadosCuentaFiltrosQuery, ClientesEstadosCuentaFiltrosResponseDto>
{
    private readonly ActualCoreBoroContext _context;

    public GetClientesEstadosCuentaFiltrosQueryHandler(ActualCoreBoroContext context)
    {
        _context = context;
    }

    public async Task<ClientesEstadosCuentaFiltrosResponseDto> Handle(GetClientesEstadosCuentaFiltrosQuery request, CancellationToken cancellationToken)
    {
        var estado = await _context.Desembolsos
            .AsNoTracking()
            .Where(desembolso => desembolso.Estado != null && desembolso.Estado != string.Empty)
            .Select(desembolso => desembolso.Estado!)
            .Distinct()
            .OrderBy(valor => valor)
            .ToListAsync(cancellationToken);

        var estadoCartera = await _context.Desembolsos
            .AsNoTracking()
            .Where(desembolso => desembolso.EstadoCartera != null && desembolso.EstadoCartera != string.Empty)
            .Select(desembolso => desembolso.EstadoCartera!)
            .Distinct()
            .OrderBy(valor => valor)
            .ToListAsync(cancellationToken);

        return new ClientesEstadosCuentaFiltrosResponseDto
        {
            Estado = estado,
            EstadoCartera = estadoCartera
        };
    }
}

