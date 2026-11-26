using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Primera version de las actividades economicas conami
/// </summary>
public partial class ActividadEconomicaV1
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;
}
