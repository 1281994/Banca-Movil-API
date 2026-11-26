using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class CategoriasEvaluacion
{
    public int Id { get; set; }

    public int CriterioId { get; set; }

    public string Nombre { get; set; } = null!;

    public int Valor { get; set; }

    public decimal? Minimo { get; set; }

    public decimal? Maximo { get; set; }

    public int? IdRef { get; set; }

    public virtual CriteriosEvaluacion Criterio { get; set; } = null!;
}
