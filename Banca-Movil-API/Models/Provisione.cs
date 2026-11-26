using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Tabla para el calculo de provisiones contables
/// </summary>
public partial class Provisione
{
    public int Id { get; set; }

    public string Clasificacion { get; set; } = null!;

    public string? TipoRiesgo { get; set; }

    /// <summary>
    /// Determina los dias minimos que entran en el rango
    /// </summary>
    public decimal? DiasMin { get; set; }

    /// <summary>
    /// determina los dias maximos que entran en el rango
    /// </summary>
    public decimal? DiasMax { get; set; }

    /// <summary>
    /// % de provisión que se aplicará
    /// </summary>
    public decimal? Provision { get; set; }

    /// <summary>
    /// AL DIA
    /// 1 A15
    /// 16 A 30
    /// </summary>
    public string? Descripcion { get; set; }
}
