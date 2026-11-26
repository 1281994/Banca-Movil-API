using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Tabla de errores de recibos ambulantes
/// </summary>
public partial class AuxLogRecibosAmbulante
{
    public int Id { get; set; }

    public string Sms { get; set; } = null!;

    public string Error { get; set; } = null!;

    public string Leido { get; set; } = null!;

    public DateTime Fecha { get; set; }
}
