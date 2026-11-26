using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class VwlistaCorte
{
    /// <summary>
    /// 01-2020, 02-2020...
    /// </summary>
    public string MesCorte { get; set; } = null!;

    /// <summary>
    /// marzo 2020, abril 2020
    /// </summary>
    public string? Descripcion { get; set; }

    public decimal? Desembolsado { get; set; }

    public decimal? Pagos { get; set; }

    public decimal? SaldoCorte { get; set; }

    public decimal? Activos { get; set; }

    public decimal? Cancelados { get; set; }
}
