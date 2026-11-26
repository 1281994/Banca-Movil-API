using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Controla entradas de dinero a cada centro de acopio
/// 
/// </summary>
public partial class Entrada
{
    public int Id { get; set; }

    public string? Origen { get; set; }

    public DateOnly? Fecha { get; set; }

    public string? DocRef { get; set; }

    public decimal? Monto { get; set; }

    public string? UsuarioRegistra { get; set; }

    public bool Anulada { get; set; }

    public string? Descripcion { get; set; }
}
