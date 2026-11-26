using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class RangosEvaluacion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int PuntajeMin { get; set; }

    public int PuntajeMax { get; set; }
}
