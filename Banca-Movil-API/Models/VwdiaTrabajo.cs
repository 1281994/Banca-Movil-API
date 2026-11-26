using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class VwdiaTrabajo
{
    public int Id { get; set; }

    public string NombreSucursal { get; set; } = null!;

    public DateOnly? Fecha { get; set; }

    public string? Estado { get; set; }
}
