using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Tabla de situacion credito segun conami
/// </summary>
public partial class SituacionCredito
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? Tipo { get; set; }
}
