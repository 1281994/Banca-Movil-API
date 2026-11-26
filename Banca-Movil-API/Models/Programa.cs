using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Controla los programas que pueden aplicar los clientes en sus creditos
/// </summary>
public partial class Programa
{
    public int Id { get; set; }

    public string Programa1 { get; set; } = null!;

    public string? Descripcion { get; set; }
}
