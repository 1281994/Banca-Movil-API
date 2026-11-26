using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class CriteriosEvaluacion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<CategoriasEvaluacion> CategoriasEvaluacions { get; set; } = new List<CategoriasEvaluacion>();
}
