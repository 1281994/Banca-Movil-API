using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class DestinoCredito
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;

    /// <summary>
    /// Programa al que puede estar asociado
    /// </summary>
    public int? IdPrograma { get; set; }
}
