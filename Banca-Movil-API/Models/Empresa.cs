using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// datos generales de la empresa
/// </summary>
public partial class Empresa
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Ruc { get; set; }

    public string? Direccion { get; set; }

    public string? Tel1 { get; set; }

    public string? Tel2 { get; set; }

    public string? Departamento { get; set; }

    public byte[]? Logo { get; set; }
}
