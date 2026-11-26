using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class VwcarteraGestor
{
    public int Codcliente { get; set; }

    public string? Cedula { get; set; }

    public string? Nombrecompleto { get; set; }

    public string Sucursal { get; set; } = null!;

    public string? Gestor { get; set; }

    /// <summary>
    /// codigo del desembolso combinado con la sucursal
    /// </summary>
    public string Codigo { get; set; } = null!;

    public DateOnly? Fecha { get; set; }

    public decimal? MontoDesembolsado { get; set; }

    public decimal? Principal { get; set; }

    public decimal? Intereses { get; set; }

    public decimal? Rubros { get; set; }

    public decimal? SaldoTotal { get; set; }
}
