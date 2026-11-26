using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class VwsaldosCartera
{
    public int Codcliente { get; set; }

    public string? Cedula { get; set; }

    public string? Nombrecompleto { get; set; }

    public string SucursalAlta { get; set; } = null!;

    public decimal? Monto { get; set; }

    public decimal? SaldoTotal { get; set; }
}
