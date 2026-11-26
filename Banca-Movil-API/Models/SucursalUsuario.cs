using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Asignar que sucursales tiene acceso el usuario
/// </summary>
public partial class SucursalUsuario
{
    public int Idusuario { get; set; }

    public int Idsucursal { get; set; }

    /// <summary>
    /// Determinar si el permiso está activo
    /// </summary>
    public bool? Activo { get; set; }

    public int? Predefinida { get; set; }

    public virtual Sucursal IdsucursalNavigation { get; set; } = null!;

    public virtual AuthUser IdusuarioNavigation { get; set; } = null!;
}
