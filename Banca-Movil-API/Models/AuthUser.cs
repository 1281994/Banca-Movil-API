using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Nueva forma de usuarios
/// </summary>
public partial class AuthUser
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string Usuario { get; set; } = null!;

    public string? Alias { get; set; }

    public string Password { get; set; } = null!;

    public string Passwordkey { get; set; } = null!;

    public DateTime? Creationdate { get; set; }

    public bool? Islockedout { get; set; }

    /// <summary>
    /// sucursal base del usuario, aunque pueda tener asignadas varias
    /// </summary>
    public string? SucursalBase { get; set; }

    public virtual ICollection<SucursalUsuario> SucursalUsuarios { get; set; } = new List<SucursalUsuario>();
}
