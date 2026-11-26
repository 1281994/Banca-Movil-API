using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Lista de municipios	
/// </summary>
public partial class Municipio
{
    public int Id { get; set; }

    public string Municipio1 { get; set; } = null!;

    public string? Departamento { get; set; }

    public int? IdSinriesgo { get; set; }

    public int? IdDepSinriesgo { get; set; }
}
