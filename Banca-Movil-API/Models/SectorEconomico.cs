using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class SectorEconomico
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? ActividadEvaluacion { get; set; }

    public int? ValorEvaluacion { get; set; }
}
