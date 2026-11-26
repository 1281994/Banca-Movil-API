using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Vwcuota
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

    public int Numdesembolso { get; set; }

    public string? Nombres { get; set; }

    public string? Apellidos { get; set; }

    public string? Nombrecompleto { get; set; }

    public int Codcliente { get; set; }

    public decimal? IntMora { get; set; }

    public string? Promotor { get; set; }

    public string? Celular { get; set; }

    public string? Direccion { get; set; }

    public DateOnly? FechaVence { get; set; }

    /// <summary>
    /// Guarda la mora que hay que cobrar por el saldo del desembolso
    /// </summary>
    public decimal? MoraPend { get; set; }

    /// <summary>
    /// Fecha que se realizo el ultimo pago, para calcular dias en mora
    /// </summary>
    public DateOnly? UltFechaPago { get; set; }

    public DateOnly? FechaDesemb { get; set; }

    public decimal? SaldoCredito { get; set; }

    public decimal SaldoSeguro { get; set; }

    public decimal SaldoMant { get; set; }

    public decimal SaldoCapacitacion { get; set; }

    public decimal SaldoGastosadmin { get; set; }

    public string Empresa { get; set; } = null!;

    public string Ruc { get; set; } = null!;

    public string Tel1 { get; set; } = null!;

    public string Tel2 { get; set; } = null!;

    public string Direccione { get; set; } = null!;

    public decimal? ValorCuota { get; set; }

    public string Sucursal { get; set; } = null!;

    /// <summary>
    /// 0=Nuevo\\\\\\\\n1=Represtamo (otro desembolso seguido del anterior)\\\\\\\\n2=Reactivacion (despues de 6 meses sin desembolsarle)
    /// </summary>
    public string? Condicion { get; set; }

    public string? Oficial { get; set; }

    public string? Desembolsador { get; set; }

    public string? Barrio { get; set; }

    public string? Negocio { get; set; }

    public decimal? MontoDesembolsado { get; set; }

    public string? FormaRecuperacion { get; set; }
}
