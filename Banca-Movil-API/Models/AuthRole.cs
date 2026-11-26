using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class AuthRole
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<AuthPerfil> Perfils { get; set; } = new List<AuthPerfil>();
}
