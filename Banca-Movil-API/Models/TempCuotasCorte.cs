using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class TempCuotasCorte
{
    public int Numcuota { get; set; }

    public Guid? DesembolsoId { get; set; }

    public DateOnly? FechaPago { get; set; }

    public decimal? Pp { get; set; }

    public decimal? Interes { get; set; }

    public decimal? Comisiones { get; set; }

    public string? Cancelada { get; set; }

    public DateOnly? FechaUltPago { get; set; }

    public decimal? Pagospp { get; set; }

    public decimal? Pagosint { get; set; }

    public decimal? Pagoscomi { get; set; }

    public bool? EnMora { get; set; }
}
