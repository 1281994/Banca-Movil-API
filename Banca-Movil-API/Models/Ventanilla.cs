using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Lista de ventanillas
/// </summary>
public partial class Ventanilla
{
    public int Id { get; set; }

    public string NombreVentanilla { get; set; } = null!;

    public int IdSucursal { get; set; }

    public virtual Ventanilla IdSucursalNavigation { get; set; } = null!;

    public virtual ICollection<Ventanilla> InverseIdSucursalNavigation { get; set; } = new List<Ventanilla>();
}
