using Banca_Movil_API.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Banca_Movil_API.Application.Clientes.EstadosCuenta;

public sealed class GetClienteEstadoCuentaQuery : IRequest<ClienteEstadoCuentaDetalleResponseDto>
{
    public int Codcliente { get; init; }
    public string Cedula { get; init; } = string.Empty;
}

public sealed class ClienteEstadoCuentaDetalleResponseDto
{
    public int Codcliente { get; set; }
    public string? Cedula { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public string? Celular { get; set; }
    public string? Direccion { get; set; }
    public string? Barrio { get; set; }
    public string? Telefono { get; set; }
    public decimal SaldoTotalCliente { get; set; }
    public ClienteEstadoCuentaDetalleResumenDto Resumen { get; set; } = new();
    public IReadOnlyList<ClienteEstadoCuentaDetalleCuentaDto> EstadosCuenta { get; set; } = Array.Empty<ClienteEstadoCuentaDetalleCuentaDto>();
}

public sealed class ClienteEstadoCuentaDetalleResumenDto
{
    public int TotalCuentas { get; set; }
    public int CuentasAbiertas { get; set; }
    public decimal MontoTotalDesembolsado { get; set; }
    public decimal SaldoTotalDesembolsos { get; set; }
    public decimal SaldoTotalCuotas { get; set; }
    public int CuotasPendientes { get; set; }
    public decimal PuntosLealtad { get; set; }
}

public sealed class ClienteEstadoCuentaDetalleCuentaDto
{
    public Guid Iddesembolso { get; set; }
    public string? Programa { get; set; }
    public DateOnly? FechaDesembolso { get; set; }
    public decimal MontoDesembolsado { get; set; }
    public decimal Intereses { get; set; }
    public decimal Tasa { get; set; }
    public int Plazo { get; set; }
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
    /// <summary>Cuotas del desembolso ordenadas por <c>no</c> (historial de pagos).</summary>
    public IReadOnlyList<ClienteEstadoCuentaCuotaHistorialDto> HistorialPagos { get; set; } = Array.Empty<ClienteEstadoCuentaCuotaHistorialDto>();
}

public sealed class ClienteEstadoCuentaCuotaHistorialDto
{
    public int Numcuota { get; set; }
    public int? No { get; set; }
    public Guid DesembolsoId { get; set; }
    public DateOnly? FechaPago { get; set; }
    public decimal? Pp { get; set; }
    public decimal? Interes { get; set; }
    public string? Cancelada { get; set; }
    public DateOnly? FechaUltPago { get; set; }
}

internal sealed class GetClienteEstadoCuentaQueryHandler : IRequestHandler<GetClienteEstadoCuentaQuery, ClienteEstadoCuentaDetalleResponseDto>
{
    private readonly ActualCoreBoroContext _context;

    public GetClienteEstadoCuentaQueryHandler(ActualCoreBoroContext context)
    {
        _context = context;
    }

    public async Task<ClienteEstadoCuentaDetalleResponseDto> Handle(GetClienteEstadoCuentaQuery request, CancellationToken cancellationToken)
    {
        var codcliente = request.Codcliente;
        var cedula = NormalizeText(request.Cedula);

        if (codcliente <= 0 || string.IsNullOrWhiteSpace(cedula))
        {
            return new ClienteEstadoCuentaDetalleResponseDto();
        }

        var cliente = await _context.Clientes
            .AsNoTracking()
            .Where(c => c.Codcliente == codcliente && c.Cedula == cedula)
            .Select(c => new ClienteBaseProjection
            {
                Codcliente = c.Codcliente,
                Cedula = c.Cedula,
                Nombrecompleto = c.Nombrecompleto,
                Nombres = c.Nombres,
                Apellidos = c.Apellidos,
                FechaNacimiento = c.FechaNacimiento,
                Celular = c.Celular,
                Direccion = c.Direccion,
                Barrio = c.Barrio,
                Telefono = c.Telefono,
                SaldoTotalCliente = c.SaldoTotalCliente ?? 0m
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (cliente is null)
        {
            return new ClienteEstadoCuentaDetalleResponseDto();
        }

        var desembolsos = await BuildDesembolsosAsync(cliente.Codcliente, cancellationToken);

        var item = new ClienteEstadoCuentaDetalleResponseDto
        {
            Codcliente = cliente.Codcliente,
            Cedula = cliente.Cedula,
            NombreCliente = BuildNombreCliente(cliente.Nombrecompleto, cliente.Nombres, cliente.Apellidos),
            Nombres = cliente.Nombres,
            Apellidos = cliente.Apellidos,
            FechaNacimiento = cliente.FechaNacimiento,
            Celular = cliente.Celular,
            Direccion = cliente.Direccion,
            Barrio = cliente.Barrio,
            Telefono = cliente.Telefono,
            SaldoTotalCliente = cliente.SaldoTotalCliente,
            EstadosCuenta = desembolsos.OrderByDescending(x => x.FechaDesembolso)
                .ThenByDescending(x => x.Iddesembolso)
                .ToList()
        };

        item.Resumen = BuildResumenCliente(item.EstadosCuenta);

        return item;
    }

    private async Task<List<ClienteEstadoCuentaDetalleCuentaDto>> BuildDesembolsosAsync(int codcliente, CancellationToken cancellationToken)
    {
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

        var rows = await (
            from desembolso in _context.Desembolsos.AsNoTracking()
            join cuotaAggregate in cuotaAggregates
                on desembolso.Iddesembolso equals cuotaAggregate.DesembolsoId into cuotaAggregateGroup
            from cuotaAggregate in cuotaAggregateGroup.DefaultIfEmpty()
            where desembolso.ClienteCod == codcliente
            select new DesembolsoProjection
            {
                Iddesembolso = desembolso.Iddesembolso,
                Programa = desembolso.Programa,
                FechaDesembolso = desembolso.Fecha,
                MontoDesembolsado = desembolso.Monto ?? 0m,
                Intereses = desembolso.Intereses ?? 0m,
                Tasa = desembolso.Tasa ?? 0m,
                Plazo = desembolso.Plazo ?? 0,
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
            })
            .ToListAsync(cancellationToken);

        var historialPorDesembolso = await BuildHistorialPagosPorDesembolsoAsync(rows, cancellationToken);

        return rows.Select(desembolso => new ClienteEstadoCuentaDetalleCuentaDto
        {
            Iddesembolso = desembolso.Iddesembolso,
            Programa = desembolso.Programa,
            FechaDesembolso = desembolso.FechaDesembolso,
            MontoDesembolsado = desembolso.MontoDesembolsado,
            Intereses = desembolso.Intereses,
            Tasa = desembolso.Tasa,
            Plazo = desembolso.Plazo,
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
            CuotasPendientes = Math.Max(0, desembolso.TotalCuotas - desembolso.CuotasPagadas),
            SaldoCuotas = desembolso.SaldoCuotas,
            HistorialPagos = historialPorDesembolso.GetValueOrDefault(desembolso.Iddesembolso, Array.Empty<ClienteEstadoCuentaCuotaHistorialDto>())
        }).ToList();
    }

    private async Task<Dictionary<Guid, IReadOnlyList<ClienteEstadoCuentaCuotaHistorialDto>>> BuildHistorialPagosPorDesembolsoAsync(
        List<DesembolsoProjection> desembolsos,
        CancellationToken cancellationToken)
    {
        if (desembolsos.Count == 0)
        {
            return new Dictionary<Guid, IReadOnlyList<ClienteEstadoCuentaCuotaHistorialDto>>();
        }

        var ids = desembolsos.Select(d => d.Iddesembolso).ToList();

        var cuotas = await _context.Cuota
            .AsNoTracking()
            .Where(c => ids.Contains(c.DesembolsoId))
            .OrderBy(c => c.DesembolsoId)
            .ThenBy(c => c.No ?? 0)
            .ThenBy(c => c.Numcuota)
            .Select(c => new ClienteEstadoCuentaCuotaHistorialDto
            {
                Numcuota = c.Numcuota,
                No = c.No,
                DesembolsoId = c.DesembolsoId,
                FechaPago = c.FechaPago,
                Pp = c.Pp,
                Interes = c.Interes,
                Cancelada = c.Cancelada,
                FechaUltPago = c.FechaUltPago
            })
            .ToListAsync(cancellationToken);

        return cuotas
            .GroupBy(c => c.DesembolsoId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<ClienteEstadoCuentaCuotaHistorialDto>)g
                    .OrderBy(x => x.No ?? 0)
                    .ThenBy(x => x.Numcuota)
                    .ToList());
    }

    private static ClienteEstadoCuentaDetalleResumenDto BuildResumenCliente(IReadOnlyList<ClienteEstadoCuentaDetalleCuentaDto> desembolsos)
    {
        return new ClienteEstadoCuentaDetalleResumenDto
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

    private static decimal CalcularPuntosLealtad(IReadOnlyList<ClienteEstadoCuentaDetalleCuentaDto> desembolsos)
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

    private static bool IsCuentaAbierta(ClienteEstadoCuentaDetalleCuentaDto desembolso)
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

    private sealed class ClienteBaseProjection
    {
        public int Codcliente { get; set; }
        public string? Cedula { get; set; }
        public string? Nombrecompleto { get; set; }
        public string? Nombres { get; set; }
        public string? Apellidos { get; set; }
        public DateOnly? FechaNacimiento { get; set; }
        public string? Celular { get; set; }
        public string? Direccion { get; set; }
        public string? Barrio { get; set; }
        public string? Telefono { get; set; }
        public decimal SaldoTotalCliente { get; set; }
    }

    private sealed class DesembolsoProjection
    {
        public Guid Iddesembolso { get; set; }
        public string? Programa { get; set; }
        public DateOnly? FechaDesembolso { get; set; }
        public decimal MontoDesembolsado { get; set; }
        public decimal Intereses { get; set; }
        public decimal Tasa { get; set; }
        public int Plazo { get; set; }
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


