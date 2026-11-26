using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Lista y detalle de trabajos realizados
/// </summary>
public partial class Trabajo
{
    public int Id { get; set; }

    public DateOnly? Fecha { get; set; }

    public string? Sucursal { get; set; }

    public string? Contacto { get; set; }

    public string? Problema { get; set; }

    public bool? Solucionado { get; set; }

    public DateOnly? FechaSolucion { get; set; }

    public decimal? Estimado { get; set; }
}
