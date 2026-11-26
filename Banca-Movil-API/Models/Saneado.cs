using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// tabla de control para creditos saneados
/// </summary>
public partial class Saneado
{
    public int Id { get; set; }

    public Guid DesembolsoId { get; set; }

    public DateOnly FechaSaneado { get; set; }

    public decimal MontoSaneado { get; set; }

    public decimal InteresSaneado { get; set; }

    public int? Dias { get; set; }
}
