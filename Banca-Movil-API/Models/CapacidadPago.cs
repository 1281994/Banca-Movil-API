using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class CapacidadPago
{
    public int Id { get; set; }

    public int ClienteCod { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal Valor { get; set; }

    public string Tipo { get; set; } = null!;
}
