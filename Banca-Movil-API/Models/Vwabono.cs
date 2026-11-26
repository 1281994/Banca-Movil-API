using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Vwabono
{
    public Guid Idabono { get; set; }

    public DateOnly FechaPago { get; set; }

    public TimeOnly? Hora { get; set; }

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

    public string? Anulado { get; set; }

    public string? Recaudador { get; set; }

    public int Codabono { get; set; }

    public int Codcliente { get; set; }

    public string? Nombres { get; set; }

    public string? Apellidos { get; set; }

    public string? Nombrecompleto { get; set; }

    /// <summary>
    /// codigo del desembolso combinado con la sucursal
    /// </summary>
    public string Numdesembolso { get; set; } = null!;

    /// <summary>
    /// Cuanto de la mora total recuperada era mora pendiente, para hacer la reversion
    /// </summary>
    public decimal? MoraPend { get; set; }

    public int Ultimo { get; set; }

    /// <summary>
    /// NORMAL= CP (creditos personales), L (limay) y numeros\nSaneados = N\nNotas = N
    /// </summary>
    public string? Tipo { get; set; }

    public decimal? Seguro { get; set; }

    public decimal? Mantenimiento { get; set; }

    public decimal? Capacitacion { get; set; }

    public decimal? Gastosadmin { get; set; }

    public string Sucursal { get; set; } = null!;

    public string? Doc { get; set; }

    /// <summary>
    /// Monto pagado total
    /// </summary>
    public decimal? Monto { get; set; }

    /// <summary>
    /// CORRIENTE, VENCIDA, SANEADA, PRORROGADA, REESTRUCTURADA
    /// </summary>
    public string? SituacionCartera { get; set; }

    public long? Dias { get; set; }
}
