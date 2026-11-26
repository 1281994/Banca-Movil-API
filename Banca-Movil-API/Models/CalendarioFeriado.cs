using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// lista de dias feriados
/// </summary>
public partial class CalendarioFeriado
{
    public DateOnly Fecha { get; set; }

    public string Descripcion { get; set; } = null!;

    /// <summary>
    /// 1 activo
    /// 0 no activo
    /// </summary>
    public int Estado { get; set; }
}
