using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class CuotaMe
{
    public string Mes { get; set; } = null!;

    public Guid DesembolsoId { get; set; }

    public int Numcuota { get; set; }

    public DateOnly? FechaPago { get; set; }

    public decimal? Saldo { get; set; }

    public decimal? SaldoIntereses { get; set; }

    /// <summary>
    /// fecha que realizo el ultimo pago para calculo de mora
    /// </summary>
    public DateOnly? FechaUltPago { get; set; }

    public decimal? SaldoSeguro { get; set; }

    public decimal? SaldoCapacitacion { get; set; }

    public decimal? SaldoGastosadmin { get; set; }

    public decimal? SaldoMant { get; set; }

    /// <summary>
    /// corresponde a la situacion del credito\\ncorriente, vencida, saneada, reestructurada, prorrogado
    /// </summary>
    public string? EstadoCartera { get; set; }

    public string? FormaRecuperacion { get; set; }
}
