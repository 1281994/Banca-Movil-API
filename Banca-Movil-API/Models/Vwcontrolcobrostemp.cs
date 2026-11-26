using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Vwcontrolcobrostemp
{
    public int Codcliente { get; set; }

    public string? Cedula { get; set; }

    public string? Nombrecompleto { get; set; }

    public int Numdesembolso { get; set; }

    public string NoDoc { get; set; } = null!;

    public DateTime? FechaIngreso { get; set; }

    public decimal Monto { get; set; }

    public string Cobrador { get; set; } = null!;

    /// <summary>
    /// Celular con el que se realizó el cobro
    /// </summary>
    public string? CelularCobra { get; set; }
}
