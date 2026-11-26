using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Tabla auxiliar para rangos de condicion de desembolso
/// </summary>
public partial class AuxCondicion
{
    public int Id { get; set; }

    /// <summary>
    /// N=NUEVO
    /// RP=REPRESTAMO
    /// RA=REACTIVACION
    /// </summary>
    public string Tipo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int? MinDias { get; set; }

    public int? MaxDias { get; set; }
}
