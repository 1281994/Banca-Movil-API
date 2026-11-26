using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class TipoDocumento
{
    public int IdTipoDocumento { get; set; }

    public string Codigo { get; set; } = null!;

    public string Valor { get; set; } = null!;
}
