using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class PlanPago
{
    public int Codpago { get; set; }

    public Guid SolicitudId { get; set; }

    public decimal? Pp { get; set; }

    public decimal? Interes { get; set; }

    public decimal? Seguro { get; set; }

    public decimal? Mantenimiento { get; set; }

    public decimal? Capacitacion { get; set; }

    public decimal? Gastosadmin { get; set; }

    public decimal? Total { get; set; }

    public DateOnly? FechaPago { get; set; }

    public virtual Solicitud Solicitud { get; set; } = null!;
}
