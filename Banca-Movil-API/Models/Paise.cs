using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Paise
{
    public int Id { get; set; }

    public string Pais { get; set; } = null!;

    public string? Nacionalidad { get; set; }
}
