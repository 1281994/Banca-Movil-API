using Banca_Movil_API.Context;
using Banca_Movil_API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Banca_Movil_API.Application.Clientes.EstadosCuenta;

public sealed class GetClientesEstadosCuentaQuery : IRequest<ClientesEstadosCuentaResponseDto>
{
    public int Limit { get; init; } = 50;
    public int Offset { get; init; }
    public string? Search { get; init; }
    public string? Estado { get; init; }
    public string? EstadoCartera { get; init; }
    public bool SoloConSaldo { get; init; }
}

public sealed class ClientesEstadosCuentaResponseDto
{
    public int Total { get; set; }
    public int Limit { get; set; }
    public int Offset { get; set; }
    public ClientesEstadosCuentaFiltersDto Filters { get; set; } = new();
    public ClientesEstadosCuentaPaginationDto Pagination { get; set; } = new();
    public ClientesEstadosCuentaPageSummaryDto PageSummary { get; set; } = new();
    public IReadOnlyList<ClienteEstadoCuentaItemDto> Items { get; set; } = Array.Empty<ClienteEstadoCuentaItemDto>();
}

public sealed class ClientesEstadosCuentaFiltersDto
{
    public string? Search { get; set; }
    public string? Estado { get; set; }
    public string? EstadoCartera { get; set; }
    public bool SoloConSaldo { get; set; }
}

public sealed class ClientesEstadosCuentaPaginationDto
{
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public bool HasPrev { get; set; }
    public bool HasNext { get; set; }
    public int PrevOffset { get; set; }
    public int NextOffset { get; set; }
}

public sealed class ClientesEstadosCuentaPageSummaryDto
{
    public int ClientesEnPagina { get; set; }
    public int CuentasEnPagina { get; set; }
    public int CuentasAbiertasEnPagina { get; set; }
    public decimal SaldoTotalPagina { get; set; }
}

public sealed class ClienteEstadoCuentaItemDto
{
    public int Codcliente { get; set; }
    public string? Cedula { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }
    public string? Celular { get; set; }
    public string? Telefono { get; set; }
    public decimal SaldoTotalCliente { get; set; }
    public ClienteResumenDto Resumen { get; set; } = new();
    public IReadOnlyList<DesembolsoEstadoCuentaDto> EstadosCuenta { get; set; } = Array.Empty<DesembolsoEstadoCuentaDto>();
}

public sealed class ClienteResumenDto
{
    public int TotalCuentas { get; set; }
    public int CuentasAbiertas { get; set; }
    public decimal MontoTotalDesembolsado { get; set; }
    public decimal SaldoTotalDesembolsos { get; set; }
    public decimal SaldoTotalCuotas { get; set; }
    public int CuotasPendientes { get; set; }
    public decimal PuntosLealtad { get; set; }
}

public sealed class DesembolsoEstadoCuentaDto
{
    public Guid Iddesembolso { get; set; }
    public string? Programa { get; set; }
    public DateOnly? FechaDesembolso { get; set; }
    public decimal MontoDesembolsado { get; set; }
    public decimal SaldoTotal { get; set; }
    public string? Estado { get; set; }
    public string? EstadoCartera { get; set; }
    public string? Condicion { get; set; }
    public string? SituacionCancela { get; set; }
    public DateOnly? FechaVence { get; set; }
    public DateOnly? UltFechaPago { get; set; }
    public int? DiasMora { get; set; }
    public int TotalCuotas { get; set; }
    public int CuotasPagadas { get; set; }
    public int CuotasPendientes { get; set; }
    public decimal SaldoCuotas { get; set; }
}

internal sealed class GetClientesEstadosCuentaQueryHandler : IRequestHandler<GetClientesEstadosCuentaQuery, ClientesEstadosCuentaResponseDto>
{
    private readonly ActualCoreBoroContext _context;

    public GetClientesEstadosCuentaQueryHandler(ActualCoreBoroContext context)
    {
        _context = context;
    }

    public async Task<ClientesEstadosCuentaResponseDto> Handle(GetClientesEstadosCuentaQuery request, CancellationToken cancellationToken)
    {
        var limit = Math.Clamp(request.Limit <= 0 ? 50 : request.Limit, 1, 500);
        var offset = Math.Max(0, request.Offset);
        var search = NormalizeText(request.Search);
        var estado = NormalizeText(request.Estado);
        var estadoCartera = NormalizeText(request.EstadoCartera);
        var soloConSaldo = request.SoloConSaldo;

        IQueryable<Cliente> clientesQuery = _context.Clientes.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search}%";
            clientesQuery = clientesQuery.Where(cliente =>
                EF.Functions.Like(cliente.Codcliente.ToString(), pattern) ||
                (cliente.Cedula != null && EF.Functions.Like(cliente.Cedula, pattern)) ||
                (cliente.Nombrecompleto != null && EF.Functions.Like(cliente.Nombrecompleto, pattern)) ||
                EF.Functions.Like((cliente.Nombres ?? string.Empty) + " " + (cliente.Apellidos ?? string.Empty), pattern));
        }

        if (!string.IsNullOrWhiteSpace(estado))
        {
            clientesQuery = clientesQuery.Where(cliente => _context.Desembolsos.Any(desembolso =>
                desembolso.ClienteCod == cliente.Codcliente && desembolso.Estado == estado));
        }

        if (!string.IsNullOrWhiteSpace(estadoCartera))
        {
            clientesQuery = clientesQuery.Where(cliente => _context.Desembolsos.Any(desembolso =>
                desembolso.ClienteCod == cliente.Codcliente && desembolso.EstadoCartera == estadoCartera));
        }

        if (soloConSaldo)
        {
            clientesQuery = clientesQuery.Where(cliente => _context.Desembolsos.Any(desembolso =>
                desembolso.ClienteCod == cliente.Codcliente && (desembolso.SaldoTotal ?? 0m) > 0m));
        }

        var clientesBase = await clientesQuery
            .Select(cliente => new ClienteEstadoCuentaBaseProjection
            {
                Codcliente = cliente.Codcliente,
                Cedula = cliente.Cedula,
                Nombrecompleto = cliente.Nombrecompleto,
                Nombres = cliente.Nombres,
                Apellidos = cliente.Apellidos,
                Celular = cliente.Celular,
                Telefono = cliente.Telefono,
                SaldoTotalCliente = cliente.SaldoTotalCliente ?? 0m
            })
            .ToListAsync(cancellationToken);

        var filteredClientCodes = clientesBase
            .Select(cliente => cliente.Codcliente)
            .ToList();

        if (filteredClientCodes.Count > 0)
        {
            var latestDisbursements = await _context.Desembolsos
                .AsNoTracking()
                .Where(desembolso =>
                    desembolso.ClienteCod.HasValue &&
                    filteredClientCodes.Contains(desembolso.ClienteCod.Value))
                .Select(desembolso => new UltimoDesembolsoProjection
                {
                    ClienteCod = desembolso.ClienteCod!.Value,
                    Fecha = desembolso.Fecha,
                    Iddesembolso = desembolso.Iddesembolso
                })
                .ToListAsync(cancellationToken);

            var latestByClient = latestDisbursements
                .GroupBy(desembolso => desembolso.ClienteCod)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .OrderByDescending(desembolso => desembolso.Fecha)
                        .ThenByDescending(desembolso => desembolso.Iddesembolso)
                        .First());

            foreach (var cliente in clientesBase)
            {
                if (!latestByClient.TryGetValue(cliente.Codcliente, out var ultimo))
                {
                    continue;
                }

                cliente.UltimaFechaDesembolso = ultimo.Fecha;
                cliente.UltimoIddesembolso = ultimo.Iddesembolso;
            }
        }

        var clientesOrdenados = clientesBase
            .OrderByDescending(cliente => cliente.UltimaFechaDesembolso)
            .ThenByDescending(cliente => cliente.UltimoIddesembolso)
            .ThenByDescending(cliente => cliente.Codcliente)
            .ToList();

        var total = clientesOrdenados.Count;
        var clientesPaginados = clientesOrdenados
            .Skip(offset)
            .Take(limit)
            .ToList();

        if (clientesPaginados.Count == 0)
        {
            return new ClientesEstadosCuentaResponseDto
            {
                Total = total,
                Limit = limit,
                Offset = offset,
                Filters = new ClientesEstadosCuentaFiltersDto
                {
                    Search = search,
                    Estado = estado,
                    EstadoCartera = estadoCartera,
                    SoloConSaldo = soloConSaldo
                },
                Pagination = new ClientesEstadosCuentaPaginationDto
                {
                    Page = total == 0 ? 1 : offset / limit + 1,
                    TotalPages = Math.Max((total + limit - 1) / limit, 1),
                    HasPrev = offset > 0,
                    HasNext = offset + limit < total,
                    PrevOffset = Math.Max(0, offset - limit),
                    NextOffset = offset + limit
                },
                PageSummary = new ClientesEstadosCuentaPageSummaryDto(),
                Items = Array.Empty<ClienteEstadoCuentaItemDto>()
            };
        }

        var clientCodes = clientesPaginados
            .Select(cliente => cliente.Codcliente)
            .ToList();

        var cuotaAggregates = _context.Cuota
            .AsNoTracking()
            .GroupBy(cuota => cuota.DesembolsoId)
            .Select(group => new CuotaAggregateProjection
            {
                DesembolsoId = group.Key,
                TotalCuotas = group.Count(),
                CuotasPagadas = group.Sum(cuota => cuota.Cancelada == "SI" ? 1 : 0),
                SaldoCuotas = group.Sum(cuota =>
                    (cuota.Saldo ?? 0m) +
                    (cuota.SaldoIntereses ?? 0m) +
                    (cuota.SaldoMora ?? 0m) +
                    (cuota.SaldoSeguro ?? 0m) +
                    (cuota.SaldoMant ?? 0m) +
                    (cuota.SaldoCapacitacion ?? 0m) +
                    (cuota.SaldoGastosadmin ?? 0m))
            });

        var accountQuery =
            from desembolso in _context.Desembolsos.AsNoTracking()
            join cuotaAggregate in cuotaAggregates
                on desembolso.Iddesembolso equals cuotaAggregate.DesembolsoId into cuotaAggregateGroup
            from cuotaAggregate in cuotaAggregateGroup.DefaultIfEmpty()
            where desembolso.ClienteCod.HasValue && clientCodes.Contains(desembolso.ClienteCod.Value)
            select new DesembolsoEstadoCuentaProjection
            {
                ClienteCod = desembolso.ClienteCod!.Value,
                Iddesembolso = desembolso.Iddesembolso,
                Programa = desembolso.Programa,
                FechaDesembolso = desembolso.Fecha,
                MontoDesembolsado = desembolso.Monto ?? 0m,
                SaldoTotal = desembolso.SaldoTotal ?? 0m,
                Estado = desembolso.Estado,
                EstadoCartera = desembolso.EstadoCartera,
                Condicion = desembolso.Condicion,
                SituacionCancela = desembolso.SituacionCancela,
                FechaVence = desembolso.FechaVence,
                UltFechaPago = desembolso.UltFechaPago,
                DiasMora = desembolso.Dias,
                TotalCuotas = cuotaAggregate != null ? cuotaAggregate.TotalCuotas : 0,
                CuotasPagadas = cuotaAggregate != null ? cuotaAggregate.CuotasPagadas : 0,
                SaldoCuotas = cuotaAggregate != null ? cuotaAggregate.SaldoCuotas : 0m
            };

        if (!string.IsNullOrWhiteSpace(estado))
        {
            accountQuery = accountQuery.Where(desembolso => desembolso.Estado == estado);
        }

        if (!string.IsNullOrWhiteSpace(estadoCartera))
        {
            accountQuery = accountQuery.Where(desembolso => desembolso.EstadoCartera == estadoCartera);
        }

        if (soloConSaldo)
        {
            accountQuery = accountQuery.Where(desembolso => desembolso.SaldoTotal > 0m || desembolso.SaldoCuotas > 0m);
        }

        var accountRows = await accountQuery
            .OrderByDescending(desembolso => desembolso.ClienteCod)
            .ThenByDescending(desembolso => desembolso.FechaDesembolso)
            .ThenByDescending(desembolso => desembolso.Iddesembolso)
            .ToListAsync(cancellationToken);

        var clientsByCode = clientesPaginados.ToDictionary(
            cliente => cliente.Codcliente,
            cliente => new ClienteEstadoCuentaItemDto
            {
                Codcliente = cliente.Codcliente,
                Cedula = cliente.Cedula,
                NombreCliente = BuildNombreCliente(cliente.Nombrecompleto, cliente.Nombres, cliente.Apellidos),
                Nombres = cliente.Nombres,
                Apellidos = cliente.Apellidos,
                Celular = cliente.Celular,
                Telefono = cliente.Telefono,
                SaldoTotalCliente = cliente.SaldoTotalCliente,
                Resumen = new ClienteResumenDto(),
                EstadosCuenta = new List<DesembolsoEstadoCuentaDto>()
            });

        var items = new List<ClienteEstadoCuentaItemDto>(clientesPaginados.Count);
        var saldoTotalPagina = 0m;
        var cuentasEnPagina = 0;
        var cuentasAbiertasEnPagina = 0;

        foreach (var desembolso in accountRows)
        {
            if (!clientsByCode.TryGetValue(desembolso.ClienteCod, out var cliente))
            {
                continue;
            }

            var cuotasPendientes = Math.Max(0, desembolso.TotalCuotas - desembolso.CuotasPagadas);
            var cuenta = new DesembolsoEstadoCuentaDto
            {
                Iddesembolso = desembolso.Iddesembolso,
                Programa = desembolso.Programa,
                FechaDesembolso = desembolso.FechaDesembolso,
                MontoDesembolsado = desembolso.MontoDesembolsado,
                SaldoTotal = desembolso.SaldoTotal,
                Estado = desembolso.Estado,
                EstadoCartera = desembolso.EstadoCartera,
                Condicion = desembolso.Condicion,
                SituacionCancela = desembolso.SituacionCancela,
                FechaVence = desembolso.FechaVence,
                UltFechaPago = desembolso.UltFechaPago,
                DiasMora = desembolso.DiasMora,
                TotalCuotas = desembolso.TotalCuotas,
                CuotasPagadas = desembolso.CuotasPagadas,
                CuotasPendientes = cuotasPendientes,
                SaldoCuotas = desembolso.SaldoCuotas
            };

            var cuentaAbierta = IsCuentaAbierta(cuenta);
            var detalleCliente = (List<DesembolsoEstadoCuentaDto>)cliente.EstadosCuenta;

            cliente.Resumen.TotalCuentas += 1;
            cliente.Resumen.CuentasAbiertas += cuentaAbierta ? 1 : 0;
            cliente.Resumen.MontoTotalDesembolsado += cuenta.MontoDesembolsado;
            cliente.Resumen.SaldoTotalDesembolsos += cuenta.SaldoTotal;
            cliente.Resumen.SaldoTotalCuotas += cuenta.SaldoCuotas;
            cliente.Resumen.CuotasPendientes += cuenta.CuotasPendientes;
            detalleCliente.Add(cuenta);

            cuentasEnPagina += 1;
            cuentasAbiertasEnPagina += cuentaAbierta ? 1 : 0;
            saldoTotalPagina += cuenta.SaldoTotal;
        }

        foreach (var cliente in clientesPaginados)
        {
            var item = clientsByCode[cliente.Codcliente];
            item.Resumen.PuntosLealtad = CalcularPuntosLealtad(item.EstadosCuenta);
            items.Add(item);
        }

        var totalPages = total == 0 ? 1 : (int)Math.Ceiling(total / (double)limit);
        var page = offset / limit + 1;

        return new ClientesEstadosCuentaResponseDto
        {
            Total = total,
            Limit = limit,
            Offset = offset,
            Filters = new ClientesEstadosCuentaFiltersDto
            {
                Search = search,
                Estado = estado,
                EstadoCartera = estadoCartera,
                SoloConSaldo = soloConSaldo
            },
            Pagination = new ClientesEstadosCuentaPaginationDto
            {
                Page = page,
                TotalPages = totalPages,
                HasPrev = offset > 0,
                HasNext = offset + limit < total,
                PrevOffset = Math.Max(0, offset - limit),
                NextOffset = offset + limit
            },
            PageSummary = new ClientesEstadosCuentaPageSummaryDto
            {
                ClientesEnPagina = items.Count,
                CuentasEnPagina = cuentasEnPagina,
                CuentasAbiertasEnPagina = cuentasAbiertasEnPagina,
                SaldoTotalPagina = saldoTotalPagina
            },
            Items = items
        };
    }

    private static ClienteResumenDto BuildResumenCliente(IReadOnlyList<DesembolsoEstadoCuentaDto> desembolsos)
    {
        return new ClienteResumenDto
        {
            TotalCuentas = desembolsos.Count,
            CuentasAbiertas = desembolsos.Count(IsCuentaAbierta),
            MontoTotalDesembolsado = desembolsos.Aggregate(0m, (acc, desembolso) => acc + desembolso.MontoDesembolsado),
            SaldoTotalDesembolsos = desembolsos.Aggregate(0m, (acc, desembolso) => acc + desembolso.SaldoTotal),
            SaldoTotalCuotas = desembolsos.Aggregate(0m, (acc, desembolso) => acc + desembolso.SaldoCuotas),
            CuotasPendientes = desembolsos.Aggregate(0, (acc, desembolso) => acc + desembolso.CuotasPendientes),
            PuntosLealtad = CalcularPuntosLealtad(desembolsos)
        };
    }

    private static decimal CalcularPuntosLealtad(IReadOnlyList<DesembolsoEstadoCuentaDto> desembolsos)
    {
        var fidelizacion = desembolsos
            .Where(desembolso =>
                string.Equals(desembolso.Programa, "FIDELIZACION", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(desembolso.Estado, "CANCELADO", StringComparison.OrdinalIgnoreCase))
            .OrderBy(desembolso => desembolso.FechaDesembolso ?? DateOnly.MinValue)
            .ThenBy(desembolso => desembolso.Iddesembolso)
            .ToList();

        decimal puntos = 0m;
        for (var i = 0; i < fidelizacion.Count; i++)
        {
            var porcentaje = i == 0 ? 0.10m : 0.15m;
            puntos += fidelizacion[i].MontoDesembolsado * porcentaje;
        }

        return puntos;
    }

    private static bool IsCuentaAbierta(DesembolsoEstadoCuentaDto desembolso)
    {
        return !string.Equals(desembolso.Estado, "CANCELADO", StringComparison.OrdinalIgnoreCase)
            || desembolso.SaldoTotal > 0m
            || desembolso.SaldoCuotas > 0m;
    }

    private static string BuildNombreCliente(string? nombreCompleto, string? nombres, string? apellidos)
    {
        if (!string.IsNullOrWhiteSpace(nombreCompleto))
        {
            return nombreCompleto.Trim();
        }

        return string.Join(" ", new[] { nombres, apellidos }
            .Where(valor => !string.IsNullOrWhiteSpace(valor))
            .Select(valor => valor!.Trim()));
    }

    private static string? NormalizeText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private sealed class ClienteEstadoCuentaBaseProjection
    {
        public int Codcliente { get; set; }
        public string? Cedula { get; set; }
        public string? Nombrecompleto { get; set; }
        public string? Nombres { get; set; }
        public string? Apellidos { get; set; }
        public string? Celular { get; set; }
        public string? Telefono { get; set; }
        public decimal SaldoTotalCliente { get; set; }
        public DateOnly? UltimaFechaDesembolso { get; set; }
        public Guid? UltimoIddesembolso { get; set; }
    }

    private sealed class UltimoDesembolsoProjection
    {
        public int ClienteCod { get; set; }
        public DateOnly? Fecha { get; set; }
        public Guid Iddesembolso { get; set; }
    }

    private sealed class DesembolsoEstadoCuentaProjection
    {
        public int ClienteCod { get; set; }
        public Guid Iddesembolso { get; set; }
        public string? Programa { get; set; }
        public DateOnly? FechaDesembolso { get; set; }
        public decimal MontoDesembolsado { get; set; }
        public decimal SaldoTotal { get; set; }
        public string? Estado { get; set; }
        public string? EstadoCartera { get; set; }
        public string? Condicion { get; set; }
        public string? SituacionCancela { get; set; }
        public DateOnly? FechaVence { get; set; }
        public DateOnly? UltFechaPago { get; set; }
        public int? DiasMora { get; set; }
        public int TotalCuotas { get; set; }
        public int CuotasPagadas { get; set; }
        public decimal SaldoCuotas { get; set; }
    }

    private sealed class CuotaAggregateProjection
    {
        public Guid DesembolsoId { get; set; }
        public int TotalCuotas { get; set; }
        public int CuotasPagadas { get; set; }
        public decimal SaldoCuotas { get; set; }
    }
}
