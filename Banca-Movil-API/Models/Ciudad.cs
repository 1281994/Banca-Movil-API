using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Lista de ciudades a trabajar
/// </summary>
public partial class Ciudad
{
    public int Idciudad { get; set; }

    public string? Ciudad1 { get; set; }

    public string? Departamento { get; set; }
}
