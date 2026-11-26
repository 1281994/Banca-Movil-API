using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Vwabonosr
{
    public Guid Idabono { get; set; }

    public int Codabono { get; set; }

    public string? Nombres { get; set; }

    public string? Apellidos { get; set; }

    public int Codcliente { get; set; }

    public int Numdesembolso { get; set; }

    public string? Recaudador { get; set; }

    public string? Nombrecompleto { get; set; }

    public DateOnly FechaPago { get; set; }

    /// <summary>
    /// principal recuperado
    /// </summary>
    public decimal? Pp { get; set; }

    /// <summary>
    /// intereses recuperados
    /// </summary>
    public decimal? Intereses { get; set; }

    /// <summary>
    /// mora total recuperada
    /// </summary>
    public decimal? Mora { get; set; }

    /// <summary>
    /// Cuanto de la mora total recuperada era mora pendiente, para hacer la reversion
    /// </summary>
    public decimal? MoraPend { get; set; }

    public string? Anulado { get; set; }

    public DateOnly? FechaDesembolso { get; set; }

    public string Sucursal { get; set; } = null!;

    public decimal? Seguro { get; set; }

    public decimal? Mantenimiento { get; set; }

    public decimal? Capacitacion { get; set; }

    public decimal? Gastosadmin { get; set; }

    public string Doc { get; set; } = null!;

    /// <summary>
    /// CORRIENTE, VENCIDA, SANEADA, PRORROGADA, REESTRUCTURADA
    /// </summary>
    public string? SituacionCartera { get; set; }

    public long? Dias { get; set; }

    public string? Gestor { get; set; }

    public string? Promotor { get; set; }

    public string? Municipio { get; set; }

    public string? Tipo { get; set; }

    public string? Ventanilla { get; set; }
}
