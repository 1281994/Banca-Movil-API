using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Tabla de periodos de cobro
/// </summary>
public partial class Periodo
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;

    public int Periodo1 { get; set; }

    public int Factor { get; set; }

    public bool? Activo { get; set; }

    public string? IdSinriesgo { get; set; }

    public string? SiglaSinriesgo { get; set; }

    public string? Plural { get; set; }

    public decimal? Base { get; set; }
}
