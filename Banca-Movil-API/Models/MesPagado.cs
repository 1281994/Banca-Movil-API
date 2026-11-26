using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Control de mensualidad por empresa
/// </summary>
public partial class MesPagado
{
    public int Id { get; set; }

    public string Mes { get; set; } = null!;

    public DateOnly FechaPago { get; set; }

    public string? Observacion { get; set; }

    public decimal? MontoDol { get; set; }
}
