using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Manejo de sucursales de la empresa	
/// </summary>
public partial class Sucursal
{
    public int Idsucursal { get; set; }

    public int Idempresa { get; set; }

    public string NombreSucursal { get; set; } = null!;

    /// <summary>
    /// codigo de municipio de la conami
    /// </summary>
    public string? CodConami { get; set; }

    public string? Telefono { get; set; }

    public string? Direccion { get; set; }

    public string? Ruc { get; set; }

    public string? Departamento { get; set; }

    public string? AvDepartamento { get; set; }

    public int? DepartamentoId { get; set; }

    public int? MunicipioId { get; set; }

    public string? Alias { get; set; }

    public string? DirSucursal { get; set; }

    public virtual ICollection<Solicitud> Solicituds { get; set; } = new List<Solicitud>();

    public virtual ICollection<SucursalUsuario> SucursalUsuarios { get; set; } = new List<SucursalUsuario>();
}
