using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Tabla para el control de los creditos que pasan a vencidos
/// </summary>
public partial class Vencido
{
    public Guid DesembolsoId { get; set; }

    public DateOnly Fecha { get; set; }

    public decimal Principal { get; set; }

    public decimal Interes { get; set; }

    public decimal? Seguro { get; set; }

    public decimal? Mantenimiento { get; set; }

    public decimal? Capacitacion { get; set; }

    public decimal? Gastosadmin { get; set; }

    public int? CantCuotas { get; set; }
}
