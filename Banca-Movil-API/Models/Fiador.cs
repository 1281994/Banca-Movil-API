using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Control de fiadores por credito
/// 
/// </summary>
public partial class Fiador
{
    public int Id { get; set; }

    public string Nombrecompleto { get; set; } = null!;

    public string Direccion { get; set; } = null!;

    public string? Celular { get; set; }

    public string Cedula { get; set; } = null!;

    public string EstadoCivil { get; set; } = null!;

    public string Profesion { get; set; } = null!;

    public Guid SolicitudId { get; set; }
}
