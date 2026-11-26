using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Listado de la forma de recuperacion del credito
/// </summary>
public partial class FormaRecuperacion
{
    public int Id { get; set; }

    public string? Sigla { get; set; }

    /// <summary>
    /// SEGUN SIN RIESGO
    /// </summary>
    public string? Descripcion { get; set; }
}
