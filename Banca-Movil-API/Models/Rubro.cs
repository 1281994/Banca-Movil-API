using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Tabla para los nombres de los rubros
/// </summary>
public partial class Rubro
{
    public int Id { get; set; }

    /// <summary>
    /// nombre a mostrar
    /// </summary>
    public string Nombre { get; set; } = null!;

    /// <summary>
    /// nombres de los rubros actuales en sistema
    /// 
    /// </summary>
    public string NombreSistema { get; set; } = null!;

    public string? SaldosSistema { get; set; }
}
