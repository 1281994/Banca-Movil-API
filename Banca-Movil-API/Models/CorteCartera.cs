using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Registrar el corte de cartera por mes
/// </summary>
public partial class CorteCartera
{
    /// <summary>
    /// 01-2020, 02-2020...
    /// </summary>
    public string MesCorte { get; set; } = null!;

    public Guid Iddesembolso { get; set; }

    /// <summary>
    /// marzo 2020, abril 2020
    /// </summary>
    public string? Descripcion { get; set; }

    /// <summary>
    /// VIGENTE, CANCELADO, SANEADO
    /// </summary>
    public string? EstadoCorte { get; set; }

    public string? EstadoActual { get; set; }

    public decimal? MontoPp { get; set; }

    public decimal? MontoInt { get; set; }

    /// <summary>
    /// seguro, mant, capacitacion
    /// </summary>
    public decimal? MontoComisiones { get; set; }

    public decimal? PagosPp { get; set; }

    public decimal? PagosInt { get; set; }

    public decimal? PagosComisiones { get; set; }

    public int? CuotasCanceladas { get; set; }

    public int? CuotasPendientes { get; set; }

    public DateOnly? UltFechaPago { get; set; }

    /// <summary>
    /// dias de vencido
    /// </summary>
    public int? Dias { get; set; }

    /// <summary>
    /// al dia, 1 a15...
    /// </summary>
    public string? Categoria { get; set; }

    public int? CuotasVencidas { get; set; }

    /// <summary>
    /// 1 0 a15
    /// 2 16  30
    /// 3 31 60
    /// 4 61 90
    /// 5 &gt; 90
    /// </summary>
    public string? Clasificacion { get; set; }

    /// <summary>
    /// codigo de la sucursal
    /// </summary>
    public int? IdOficina { get; set; }

    /// <summary>
    /// 6 Activo\n7 Cancelado
    /// 10 Saneado
    /// </summary>
    public int? IdEstadoCredito { get; set; }

    /// <summary>
    /// 1 Vigente
    /// 2 Prorrogado
    /// 3 Reestructurado
    /// 4 Vencido
    /// 5 Cobro Judicial
    /// 6 Saneado
    /// </summary>
    public int? IdSituacionCredito { get; set; }

    public string? PasoAVencidoEnMes { get; set; }

    public decimal? SaldoAntVigente { get; set; }

    public decimal? SaldoAntVencido { get; set; }

    public decimal? SaldoActualVigente { get; set; }

    public decimal? SaldoActualVencido { get; set; }

    public decimal? PagosRecibidosCapital { get; set; }

    public decimal? NuevosDesembolsosCapital { get; set; }

    public decimal? CapitalReclasificadoAVencido { get; set; }

    public decimal? SaldoAnt { get; set; }

    public DateOnly? FechaDiasMora { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    /// <summary>
    /// Monto principal
    /// </summary>
    public decimal? SaldoPp { get; set; }

    /// <summary>
    /// si, no, - para indefinidos y que se calulcan despues
    /// </summary>
    public string? Saneado { get; set; }

    public decimal? InteresCorriente { get; set; }

    public decimal? InteresVencidos { get; set; }

    public int? DiasPorVencer { get; set; }

    public decimal? MtoSaneado { get; set; }

    public decimal? Tc { get; set; }

    public decimal? MtoEnMora { get; set; }

    public decimal? SaldoInt { get; set; }

    /// <summary>
    /// CORRIENTE, INCOBRABLE, JUDICIAL
    /// </summary>
    public string? EstadoCartera { get; set; }

    /// <summary>
    /// dias desde la cuota en mora
    /// </summary>
    public int? DiasMora { get; set; }

    public string? Gestorcorte { get; set; }

    /// <summary>
    /// saldo pp pendiente a recuperar en el mes siguiente
    /// </summary>
    public decimal? PpMesSiguiente { get; set; }

    public decimal? IntMesSiguiente { get; set; }

    /// <summary>
    /// saldo de comisiones del mes siguiente (seguro, capacitacion, etc)
    /// </summary>
    public decimal? SegMesSiguiente { get; set; }

    public decimal? ManMesSiguiente { get; set; }

    public decimal? CapMesSiguiente { get; set; }

    public decimal? GasMesSiguiente { get; set; }

    /// <summary>
    /// saldo total de vencidos con mas de 4 cuotas
    /// </summary>
    public decimal? SaldoTotalCorte { get; set; }

    public string? FormaRecuperacion { get; set; }

    public string? Codcredito { get; set; }

    public decimal? DiasCorte { get; set; }

    public int? PlazoDias { get; set; }

    public decimal? TasaPeriodo { get; set; }

    public decimal? TasaDiaria { get; set; }

    public string? CateEstadisticas { get; set; }

    public string? NivelRiesgo { get; set; }

    public decimal? MontoProvision { get; set; }
}
