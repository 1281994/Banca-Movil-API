using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Crear un perfil de usuario
/// </summary>
public partial class AuthPerfil
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<AuthRole> Roles { get; set; } = new List<AuthRole>();
}
