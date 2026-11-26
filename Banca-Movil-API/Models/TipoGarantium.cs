using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// catalogo de garantias
/// </summary>
public partial class TipoGarantium
{
    public int Id { get; set; }

    public string Tipo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
