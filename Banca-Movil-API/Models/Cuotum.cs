using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Cuotum
{
    public int Numcuota { get; set; }

    public int? No { get; set; }

    public Guid DesembolsoId { get; set; }

    public DateOnly? FechaPago { get; set; }

    public decimal? Pp { get; set; }

    public decimal? Interes { get; set; }

    public decimal? Saldo { get; set; }

    public decimal? SaldoIntereses { get; set; }

    public decimal? SaldoMora { get; set; }

    public string? Cancelada { get; set; }

    /// <summary>
    /// fecha que realizo el ultimo pago para calculo de mora
    /// </summary>
    public DateOnly? FechaUltPago { get; set; }

    public decimal? Seguro { get; set; }

    public decimal? Mantenimiento { get; set; }

    public decimal? SaldoSeguro { get; set; }

    public decimal? SaldoMant { get; set; }

    public decimal? Capacitacion { get; set; }

    public decimal? Gastosadmin { get; set; }

    public decimal? SaldoCapacitacion { get; set; }

    public decimal? SaldoGastosadmin { get; set; }

    /// <summary>
    /// Almacena los dias de atraso que tuvo la cuota al momento de ser cancelada
    /// </summary>
    public int? Dias { get; set; }

    public decimal? SaldoInteres { get; set; }

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
