using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Lista de beneficiarios
/// </summary>
public partial class BeneficiariosSeguroCliente
{
    public string CedulaCliente { get; set; } = null!;

    public string CedulaBeneficiario { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    /// <summary>
    /// TITULAR
    /// HIJO
    /// HIJA
    /// CONYUGE
    /// </summary>
    public string Tipo { get; set; } = null!;

    /// <summary>
    /// MADRE
    /// HIJO
    /// HIJA
    /// SOBRINO
    /// </summary>
    public string Parentesco { get; set; } = null!;

    public string FechaNacimiento { get; set; } = null!;

    public string? Observaciones { get; set; }

    public string? Telefono { get; set; }

    public DateTime? FechaRegistro { get; set; }

    /// <summary>
    /// Nacional
    /// Extrangero
    /// </summary>
    public string? Tipopersona { get; set; }
}
