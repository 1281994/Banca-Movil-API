using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class DesembolsoTmp
{
    public Guid Iddesembolso { get; set; }

    public DateOnly? Fecha { get; set; }

    public decimal? Monto { get; set; }

    public decimal? Intereses { get; set; }

    public decimal? Tasa { get; set; }

    public int? Plazo { get; set; }

    public decimal? InteresTotal { get; set; }

    /// <summary>
    /// corresponde a la situacion del credito
    /// corriente, vencida, saneada, reestructurada, prorrogado
    /// </summary>
    public string? EstadoCartera { get; set; }

    /// <summary>
    /// pendiente(VIGENTE)\ncancelado
    /// </summary>
    public string? Estado { get; set; }

    public string? Promotor { get; set; }

    public int? ClienteCod { get; set; }

    public string? Anulado { get; set; }

    public decimal? Tc { get; set; }

    public int Numdesembolso { get; set; }

    public decimal? IntMora { get; set; }

    public DateOnly? FechaVence { get; set; }

    /// <summary>
    /// Guarda la mora que hay que cobrar por el saldo del desembolso
    /// </summary>
    public decimal? MoraPend { get; set; }

    /// <summary>
    /// Fecha que se realizo el ultimo pago, para calcular dias en mora
    /// </summary>
    public DateOnly? UltFechaPago { get; set; }

    /// <summary>
    /// para actualizar el saldo del desembolso
    /// </summary>
    public bool? ActSaldo { get; set; }

    public int? CantPagos { get; set; }

    public decimal? Mantenimiento { get; set; }

    public decimal? Seguro { get; set; }

    public decimal? TasaMant { get; set; }

    public decimal? TasaSeguro { get; set; }

    public decimal? SaldoTotal { get; set; }

    public decimal? Capacitacion { get; set; }

    public decimal? Gastosadmin { get; set; }

    public decimal? TasaCapacitacion { get; set; }

    public decimal? TasaGastosadmin { get; set; }

    public string Sucursal { get; set; } = null!;

    public bool? Saneado { get; set; }

    /// <summary>
    /// 0=Nuevo\\\\\\\\n1=Represtamo (otro desembolso seguido del anterior)\\\\\\\\n2=Reactivacion (despues de 6 meses sin desembolsarle)
    /// </summary>
    public string? Condicion { get; set; }

    /// <summary>
    /// 1 Nacional Mto valor
    /// 2 Nacional sin Mto
    /// 3 Extranjera
    /// </summary>
    public int? IdMoneda { get; set; }

    /// <summary>
    /// cedula del analista
    /// </summary>
    public string? IdAnalista { get; set; }

    /// <summary>
    /// 1 Empresarial\\n2 Personal
    /// </summary>
    public int? IdTipoCredito { get; set; }

    public int? IdModalidadCredito { get; set; }

    public string? Modalidad { get; set; }

    public int? IdSectorEconomico { get; set; }

    public string? SectorEconomico { get; set; }

    public string? Gestor { get; set; }

    /// <summary>
    /// Fecha en que cambia el estado de la cartera, corriente, incobrable, cobro judicial
    /// </summary>
    public DateOnly? FechaEstado { get; set; }

    /// <summary>
    /// dais de atraso o adelanto que tuvo el credito al momento de cancelarlo
    /// </summary>
    public int? Dias { get; set; }

    /// <summary>
    /// Clasificacion del caredito de acuerdo al promedio de dias de atraso
    /// </summary>
    public string? Clasificacion { get; set; }

    /// <summary>
    /// codigo del desembolso combinado con la sucursal
    /// </summary>
    public string Codigo { get; set; } = null!;

    /// <summary>
    /// Registro de la fecha del desembolso anterior
    /// </summary>
    public DateOnly? FechaUltDesembolso { get; set; }

    /// <summary>
    /// 1 Cancela en el mismo mes que vencia
    /// 0 Cancela en un mes diferente al vencimiento, unido con los dias se puede determinar si es anticipado (negativos) o vencidos(positivos)
    /// </summary>
    public bool? CancelaEnMes { get; set; }

    /// <summary>
    /// ANTICIPADO\nCORRIENTE\nANTERIOR\nSe refiere a la condicion del nuevo credito con respecto a la cancelacion del credito anterior
    /// </summary>
    public string? TipoCondicion { get; set; }

    /// <summary>
    /// Situacion del credito al cancelarlo
    /// </summary>
    public string? SituacionCancela { get; set; }

    public DateTime? FechaAnula { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? Desembolsador { get; set; }

    public DateTime FechaModificacion { get; set; }

    public DateOnly? FechaPrimerPago { get; set; }
}
