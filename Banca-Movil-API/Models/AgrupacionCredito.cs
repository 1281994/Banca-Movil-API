using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Tabla auxiliar de conami, para la agrupacion de creditos
/// </summary>
public partial class AgrupacionCredito
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;
}
