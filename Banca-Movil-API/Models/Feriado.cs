using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Control de dias que el sistema no tomará en cuenta para plan de pago
/// </summary>
public partial class Feriado
{
    public DateOnly Fecha { get; set; }

    public string Descripcion { get; set; } = null!;
}
