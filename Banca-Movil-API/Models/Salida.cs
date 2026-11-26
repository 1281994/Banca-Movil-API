using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Controla las salidas de dinero en cada centro de acopio
/// 
/// </summary>
public partial class Salida
{
    public int Id { get; set; }

    public string? Concepto { get; set; }

    public DateOnly? Fecha { get; set; }

    public string? DocRef { get; set; }

    public decimal? Monto { get; set; }

    public string? Destino { get; set; }

    public string? Descripcion { get; set; }

    public bool Anulada { get; set; }

    public string? UsuarioRegistra { get; set; }
}
