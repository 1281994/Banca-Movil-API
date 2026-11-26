using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// TAbla de promotores
/// </summary>
public partial class Analistum
{
    /// <summary>
    /// cedula
    /// </summary>
    public string Id { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Sucursal { get; set; } = null!;

    /// <summary>
    /// Segun conami\n0 NA\n1 Femenino\n2 Masculino
    /// </summary>
    public int Genero { get; set; }

    public string? Cargo { get; set; }

    /// <summary>
    /// campo temporal para ligar con conami y desembolsos
    /// </summary>
    public string? Alias { get; set; }

    /// <summary>
    /// PAra determinar si se puede usar para asignarlo a una cartera, tambien para la busqueda de promotores
    /// </summary>
    public bool? SePuedeAsignar { get; set; }

    /// <summary>
    /// ACTIVO, INACTIVO
    /// </summary>
    public string? Estado { get; set; }

    /// <summary>
    /// Celular asignado para cobrar
    /// </summary>
    public string? CelAsignado { get; set; }

    /// <summary>
    /// id de usuario asignado
    /// </summary>
    public int? Iduser { get; set; }

    /// <summary>
    /// Cobrador asignado temporal o permanente a la cartera del gestor
    /// </summary>
    public string? Cobrador { get; set; }

    public string? CedulaAnalista { get; set; }

    public int? IdTipoDocumento { get; set; }
}
