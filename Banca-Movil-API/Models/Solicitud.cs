using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Solicitu de credito
/// </summary>
public partial class Solicitud
{
    public Guid Idsolicitud { get; set; }

    public int ClienteCod { get; set; }

    public DateOnly Fecha { get; set; }

    public decimal MontoSolicitado { get; set; }

    public decimal MontoAprobado { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaUltModificacion { get; set; }

    /// <summary>
    /// Es el mismo promotor
    /// </summary>
    public string UsuarioRegistra { get; set; } = null!;

    public string? UsuarioModifica { get; set; }

    public decimal CuotaPuedePagar { get; set; }

    public decimal PlazoMeses { get; set; }

    public decimal TasaIntMensual { get; set; }

    public int CantCuotas { get; set; }

    /// <summary>
    /// 1,7,15,30
    /// </summary>
    public int Periodo { get; set; }

    public decimal ValorTotalGarantia { get; set; }

    public int IdPromotor { get; set; }

    public string? Estado { get; set; }

    public string Sucursal { get; set; } = null!;

    public int IdSucursal { get; set; }

    public string DestinoCredito { get; set; } = null!;

    public string? ComentarioPromotor { get; set; }

    public DateOnly? FechaDesembolso { get; set; }

    /// <summary>
    /// Format con siglas de la sucursal + consecutivo
    /// </summary>
    public string? Codsolicitud { get; set; }

    public int? Consecutivo { get; set; }

    public DateOnly? FechaEvaluacion { get; set; }

    public decimal? CuotaAprobada { get; set; }

    public decimal? PlazoAprobado { get; set; }

    public decimal? TasaIntAprobada { get; set; }

    public int? CantCuotasAprobadas { get; set; }

    public decimal? TasaIntSeguro { get; set; }

    public decimal? TasaIntMant { get; set; }

    public decimal? TasaIntCapac { get; set; }

    public decimal? TasaIntGastos { get; set; }

    public string? Gestor { get; set; }

    public int? IdGestor { get; set; }

    public string? ModalidadCredito { get; set; }

    public int? IdModalidad { get; set; }

    public string? SectorEconomico { get; set; }

    public int? IdSectorEconomico { get; set; }

    public string? Desembolsador { get; set; }

    public string? OrigenFondo { get; set; }

    public bool? EntregaCedula { get; set; }

    public bool? EntregaFotoDomicilio { get; set; }

    public bool? EntregaFactServicio { get; set; }

    public bool? EntregaFotoGarantia { get; set; }

    public bool? EntregaFotoNegocio { get; set; }

    public bool? EntregaUbicacionGeo { get; set; }

    public string? ComentarioEvaluacion { get; set; }

    /// <summary>
    /// Primer fecha de pago
    /// </summary>
    public DateOnly? FechaInicial { get; set; }

    public int? FactorPeriodo { get; set; }

    /// <summary>
    /// Fecha vencimiento
    /// </summary>
    public DateOnly? FechaFinal { get; set; }

    /// <summary>
    /// Para determinar donde se hizo el cambio de estado
    /// </summary>
    public string? OrigenEstado { get; set; }

    public string? ComentarioDesembolsador { get; set; }

    public string? PeriodoDes { get; set; }

    public DateOnly? SegFechaInicial { get; set; }

    public decimal? TasaMora { get; set; }

    public decimal? Tim { get; set; }

    public int? TipoGarantia { get; set; }

    public string? NombreFiador { get; set; }

    public string? DirFiador { get; set; }

    public string? CelularFiador { get; set; }

    public string? CedulaFiador { get; set; }

    public string? EstadoCivilFiador { get; set; }

    public string? ProfesionFiador { get; set; }

    public string? TipoGarantiaDesc { get; set; }

    public string? Programa { get; set; }

    public decimal? Base { get; set; }

    public virtual ICollection<Garantium> Garantia { get; set; } = new List<Garantium>();

    public virtual Sucursal IdSucursalNavigation { get; set; } = null!;

    public virtual ICollection<PlanPago> PlanPagos { get; set; } = new List<PlanPago>();
}
