using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Vwmicroseguro
{
    public string? Cedula { get; set; }

    public string? Nombres { get; set; }

    public string? Apellidos { get; set; }

    public string Sexo { get; set; } = null!;

    public string? Direccion { get; set; }

    public DateOnly? FechaInicia { get; set; }

    public DateOnly? FechaVence { get; set; }

    public decimal? Monto { get; set; }

    /// <summary>
    /// TITULAR
    /// HIJO
    /// HIJA
    /// CONYUGE
    /// </summary>
    public string Tipo { get; set; } = null!;

    public string Beneficiario { get; set; } = null!;

    public string CedulaBeneficiario { get; set; } = null!;

    public string FechaNacimiento { get; set; } = null!;

    /// <summary>
    /// MADRE
    /// HIJO
    /// HIJA
    /// SOBRINO
    /// </summary>
    public string Parentesco { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Observaciones { get; set; }

    public string? Departamento { get; set; }

    public double? Edad { get; set; }
}
