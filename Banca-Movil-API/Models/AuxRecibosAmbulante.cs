using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Tabla para almacenar los recibos ambulantes de los cobradores por dia
/// </summary>
public partial class AuxRecibosAmbulante
{
    public int Id { get; set; }

    public string NoDoc { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public int Codcliente { get; set; }

    public int Numdesembolso { get; set; }

    public decimal Monto { get; set; }

    public string Cobrador { get; set; } = null!;

    /// <summary>
    /// Celular con el que se realizó el cobro
    /// </summary>
    public string? CelularCobra { get; set; }

    public bool Arqueado { get; set; }

    public string? UsuarioArquea { get; set; }

    public DateOnly? FechaArqueo { get; set; }

    public DateTime? FechaIngreso { get; set; }

    /// <summary>
    /// indica si el recibo ya se aplicó al credito
    /// </summary>
    public bool? Aplicado { get; set; }

    /// <summary>
    /// longitud
    /// </summary>
    public string? Lon { get; set; }

    /// <summary>
    /// latitud
    /// </summary>
    public string? Lat { get; set; }

    /// <summary>
    /// codigo generado en la app
    /// </summary>
    public string? Codigo { get; set; }
}
