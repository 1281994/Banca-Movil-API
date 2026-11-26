using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class VwclientesInactivo
{
    public string? Cedula { get; set; }

    public int Codcliente { get; set; }

    public string Empresa { get; set; } = null!;

    public string? Nombrecompleto { get; set; }

    public string SucursalAlta { get; set; } = null!;

    public string? Celular { get; set; }

    public string? Direccion { get; set; }

    public decimal? Saldo { get; set; }

    public long CantDesemb { get; set; }

    public DateOnly? UltDesemb { get; set; }

    public string? UltPromotor { get; set; }

    public string? Monto { get; set; }

    public int? Dias { get; set; }
}
