using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Control del dia de trabajo activo para cada sucursal
/// </summary>
public partial class DiaTrabajo
{
    /// <summary>
    /// Guardará la fecha actual de trabajo por cada sucursal, cuando se cierre la fecha, se marca el estado a cerrado, y cuando se cree la nueva fecha de trabajo (apertura) se elimina la fecha anterior y se deja la nueva
    /// </summary>
    public int Idsucursal { get; set; }

    public DateOnly Fecha { get; set; }

    public string Estado { get; set; } = null!;
}
