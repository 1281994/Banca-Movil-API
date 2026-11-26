using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Vwpago
{
    public Guid Idpago { get; set; }

    public DateOnly Fecha { get; set; }

    public decimal? Pp { get; set; }

    public decimal? Intereses { get; set; }

    public decimal? Mora { get; set; }

    public int CuotaNo { get; set; }

    public string? Anulado { get; set; }

    /// <summary>
    /// 0 no actualizar en el trigger el saldo de la cuota
    /// 1 actualizar en el trigger el saldo de la cuota
    /// </summary>
    public bool? ActSaldo { get; set; }

    /// <summary>
    /// Guarda la mora que habia pendiente o saldo antes de aplicar el pago
    /// </summary>
    public decimal? MoraPend { get; set; }

    /// <summary>
    /// Persona que realizo el cobro
    /// </summary>
    public string? Recaudador { get; set; }

    /// <summary>
    /// La mora que se calculo antes de realizar el pago y que sirve para revertir el mismo
    /// </summary>
    public decimal? MoraActual { get; set; }

    public int Codpago { get; set; }

    public string? Nombres { get; set; }

    public string? Apellidos { get; set; }

    public string? Nombrecompleto { get; set; }

    public int Numdesembolso { get; set; }

    /// <summary>
    /// A  anular
    /// R restaurar
    /// N nada
    /// Para usar en los triggers
    /// </summary>
    public string? Accion { get; set; }

    public int Numcuota { get; set; }

    public string Sucursal { get; set; } = null!;
}
