using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Tcambio
{
    public DateOnly Fecha { get; set; }

    public double Valor { get; set; }
}
