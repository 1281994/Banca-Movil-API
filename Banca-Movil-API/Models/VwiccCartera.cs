using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class VwiccCartera
{
    public int? CantidadCuotas { get; set; }

    public int CantidadProrrogas { get; set; }

    public int ComisionAcumuladasPorCobrar { get; set; }

    public int? CuotasVencidas { get; set; }

    /// <summary>
    /// dias de vencido
    /// </summary>
    public int? DiasMoraInteres { get; set; }

    /// <summary>
    /// dias de vencido
    /// </summary>
    public int? DiasMoraPrincipal { get; set; }

    public DateOnly? FechaOtorgamiento { get; set; }

    public DateOnly? FechaVencimientoCredito { get; set; }

    /// <summary>
    /// 1 0 a15
    /// 2 16  30
    /// 3 31 60
    /// 4 61 90
    /// 5 &gt; 90
    /// </summary>
    public string? IdClasificacionCredito { get; set; }

    public int IdTipoCredito { get; set; }

    public string IdCredito { get; set; } = null!;

    public string IdCreditoAnterior { get; set; } = null!;

    public int? IdDestinoCredito { get; set; }

    public int IdGarantia { get; set; }

    public int IdLinea { get; set; }

    public int IdModalidadCredito { get; set; }

    /// <summary>
    /// 1 Nacional Mto valor
    /// 2 Nacional sin Mto
    /// 3 Extranjera
    /// </summary>
    public int? IdMoneda { get; set; }

    /// <summary>
    /// CAMBIAR A VARCHAR(8)
    /// </summary>
    public int? IdMunicipio { get; set; }

    /// <summary>
    /// codigo de la sucursal
    /// </summary>
    public int? IdOficina { get; set; }

    public int IdOrigenRecursos { get; set; }

    public int IdPeriodoCobroInteres { get; set; }

    public int IdPeriodoCobroPrincipal { get; set; }

    public string IdSindicado { get; set; } = null!;

    /// <summary>
    /// 1 Vigente
    /// 2 Prorrogado
    /// 3 Reestructurado
    /// 4 Vencido
    /// 5 Cobro Judicial
    /// 6 Saneado
    /// </summary>
    public int? IdSituacionCredito { get; set; }

    public int IdTipoAgrupacionCredito { get; set; }

    public decimal? InteresCorriente { get; set; }

    public decimal? InteresVencidos { get; set; }

    public int MontoAdjudicacionCredito { get; set; }

    public decimal? MtoInteresesPorVencer030 { get; set; }

    public decimal? MtoInteresesPorVencer060 { get; set; }

    public decimal? MtoInteresesPorVencer090 { get; set; }

    public decimal? MtoInteresesPorVencer120 { get; set; }

    public decimal? MtoInteresesPorVencer180 { get; set; }

    public decimal? MtoInteresesPorVencer360 { get; set; }

    public decimal? MtoInteresesPorVencerMas360 { get; set; }

    public decimal? MtoOriginal { get; set; }

    public decimal? MtoPorVencer030 { get; set; }

    public decimal? MtoPorVencer060 { get; set; }

    public decimal? MtoPorVencer090 { get; set; }

    public decimal? MtoPorVencer120 { get; set; }

    public decimal? MtoPorVencer180 { get; set; }

    public decimal? MtoPorVencer360 { get; set; }

    public decimal? MtoPorVencerMas360 { get; set; }

    public int MtoProrrogado { get; set; }

    public decimal? MtoSaneado { get; set; }

    public decimal? MtoVencido015 { get; set; }

    public decimal? MtoVencido030 { get; set; }

    public decimal? MtoVencido060 { get; set; }

    public decimal? MtoVencido090 { get; set; }

    public decimal? MtoVencido120 { get; set; }

    public decimal? MtoVencido180 { get; set; }

    public decimal? MtoVencido360 { get; set; }

    public decimal? MtoVencidoMas360 { get; set; }

    public string Observaciones { get; set; } = null!;

    public int OtrasComisionesPorCobrar { get; set; }

    public int Provision { get; set; }

    /// <summary>
    /// Monto principal
    /// </summary>
    public decimal? Saldo { get; set; }

    public int Tasa { get; set; }

    public int TasaCostoEfectiva { get; set; }

    public decimal? TasaContrato { get; set; }

    public decimal? TipoCambioOficial { get; set; }

    public int IdSectorEconomico { get; set; }

    public int IdMetAtencion { get; set; }

    /// <summary>
    /// 1 Urbana\n2 Rural
    /// </summary>
    public int? IdTipoZona { get; set; }

    public byte[]? FechaUltimaProrroga { get; set; }

    public int PlazoProrroga { get; set; }

    public DateOnly? FechaEstado { get; set; }

    /// <summary>
    /// 6 Activo\n7 Cancelado
    /// 10 Saneado
    /// </summary>
    public int? IdEstadoCredito { get; set; }

    public string CtaContable { get; set; } = null!;

    public int IdMonedaLinea { get; set; }

    public decimal? MtoEnMora { get; set; }

    public string IdCreditoGrupo { get; set; } = null!;

    /// <summary>
    /// cedula del analista (promotor) debe coincidir con el campo promotor
    /// </summary>
    public string? IdAnalista { get; set; }

    /// <summary>
    /// dias de vencido
    /// </summary>
    public int? Dias { get; set; }
}
