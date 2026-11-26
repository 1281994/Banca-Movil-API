using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Vwdesembolso
{
    public Guid Iddesembolso { get; set; }

    public DateOnly? Fecha { get; set; }

    public decimal? Monto { get; set; }

    public decimal? Intereses { get; set; }

    public decimal? Tasa { get; set; }

    /// <summary>
    /// cantidad de cuotas
    /// </summary>
    public int? Plazo { get; set; }

    public decimal? InteresTotal { get; set; }

    /// <summary>
    /// corresponde a la situacion del credito\\ncorriente, vencida, saneada, reestructurada, prorrogado
    /// </summary>
    public string? EstadoCartera { get; set; }

    /// <summary>
    /// pendiente(VIGENTE)\ncancelado
    /// </summary>
    public string? Estado { get; set; }

    public string? Promotor { get; set; }

    public int? ClienteCod { get; set; }

    public string? Anulado { get; set; }

    public decimal Tc { get; set; }

    public int Numdesembolso { get; set; }

    public string? Nombres { get; set; }

    public string? Apellidos { get; set; }

    public string? Nombrecompleto { get; set; }

    public string? Cedula { get; set; }

    public decimal? IntMora { get; set; }

    public DateOnly? FechaVence { get; set; }

    public string Vencido { get; set; } = null!;

    public decimal MoraPend { get; set; }

    /// <summary>
    /// Fecha que se realizo el ultimo pago, para calcular dias en mora
    /// </summary>
    public DateOnly? UltFechaPago { get; set; }

    /// <summary>
    /// pendiente(VIGENTE)\ncancelado
    /// </summary>
    public string? EstadoDesembolso { get; set; }

    public string? Direccion { get; set; }

    public string? Celular { get; set; }

    public decimal? Saldo { get; set; }

    public int? CantPagos { get; set; }

    public decimal? Seguro { get; set; }

    public decimal? Mantenimiento { get; set; }

    public decimal? Capacitacion { get; set; }

    public decimal? Gastosadmin { get; set; }

    public string Sucursal { get; set; } = null!;

    public decimal TasaT { get; set; }

    public string Empresa { get; set; } = null!;

    public decimal SaldoVigente { get; set; }

    public string Saneado { get; set; } = null!;

    /// <summary>
    /// 0=Nuevo\\\\\\\\n1=Represtamo (otro desembolso seguido del anterior)\\\\\\\\n2=Reactivacion (despues de 6 meses sin desembolsarle)
    /// </summary>
    public string? Condicion { get; set; }

    public string Sexo { get; set; } = null!;

    public string? Oficial { get; set; }

    public DateOnly? UltFechaVence { get; set; }

    public DateOnly? FechaPagoIni { get; set; }

    public string Desembolsador { get; set; } = null!;

    public string? Ventanilla { get; set; }

    public string? Negocio { get; set; }
}
