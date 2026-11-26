using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Lista de garantias por desembolso
/// </summary>
public partial class Garantium
{
    public int Idgarantia { get; set; }

    public Guid SolicitudId { get; set; }

    public string Articulo { get; set; } = null!;

    public string Modelo { get; set; } = null!;

    public string Serie { get; set; } = null!;

    public string Color { get; set; } = null!;

    public string EstadoArticulo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public decimal Valor { get; set; }

    public virtual Solicitud Solicitud { get; set; } = null!;
}
