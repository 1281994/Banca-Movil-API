using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class ActividadEconomica
{
    public int Id { get; set; }

    public string? DescGeneral { get; set; }

    public string Descripcion { get; set; } = null!;

    /// <summary>
    /// PAra identificar el nive. y si se puede asignar o no al cliente
    /// </summary>
    public int? Nivel { get; set; }
}
