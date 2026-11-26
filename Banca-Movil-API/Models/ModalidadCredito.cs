using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Tabla para el control de la modalidad del credito
/// </summary>
public partial class ModalidadCredito
{
    public int Id { get; set; }

    /// <summary>
    /// id_modalidad_credito
    /// </summary>
    public string Descripcion { get; set; } = null!;
}
