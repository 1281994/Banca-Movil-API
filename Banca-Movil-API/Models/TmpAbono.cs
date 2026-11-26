using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// tabla temporal para guardar pruebas de abono
/// </summary>
public partial class TmpAbono
{
    public int Id { get; set; }

    public int Codigo { get; set; }

    public decimal Monto { get; set; }

    public DateTime Fecha { get; set; }

    public DateTime? FechaInsertado { get; set; }
}
