using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Vwestadocuentum
{
    public Guid Iddesembolso { get; set; }

    public string Empresa { get; set; } = null!;

    public string Ruc { get; set; } = null!;

    public string Tel1 { get; set; } = null!;

    public string Tel2 { get; set; } = null!;

    public string Direccion { get; set; } = null!;

    public string? Cedula { get; set; }

    public string? Cliente { get; set; }

    public DateOnly? Fecha { get; set; }

    public decimal? Monto { get; set; }

    public decimal? Intereses { get; set; }

    public decimal? Seguro { get; set; }

    public decimal? Mantenimiento { get; set; }

    public DateOnly? FechaVence { get; set; }

    public string Promotor { get; set; } = null!;

    public int? ClienteCod { get; set; }

    public int Numdesembolso { get; set; }

    public decimal? SaldoTotal { get; set; }

    public long Codabono { get; set; }

    public DateOnly? FechaPago { get; set; }

    /// <summary>
    /// Monto pagado total
    /// </summary>
    public decimal? TotalAbonado { get; set; }

    public decimal PrincipalRecup { get; set; }

    public decimal InteresRecup { get; set; }

    public decimal SeguroRecup { get; set; }

    public decimal MoraRecup { get; set; }

    public decimal MantRecup { get; set; }

    public decimal CapacRecup { get; set; }

    public decimal GastosRecup { get; set; }

    /// <summary>
    /// NORMAL= CP (creditos personales), L (limay) y numeros\nSaneados = N\nNotas = N
    /// </summary>
    public string? Tipo { get; set; }
}
