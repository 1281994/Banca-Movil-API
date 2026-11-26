using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class VwdesembolsosSistema
{
    public Guid Iddesembolso { get; set; }

    public DateOnly? Fecha { get; set; }

    public decimal? Monto { get; set; }

    public decimal? TasaT { get; set; }

    /// <summary>
    /// cantidad de cuotas
    /// </summary>
    public int? Plazo { get; set; }

    /// <summary>
    /// corresponde a la situacion del credito\\ncorriente, vencida, saneada, reestructurada, prorrogado
    /// </summary>
    public string? EstadoCartera { get; set; }

    /// <summary>
    /// pendiente(VIGENTE)\ncancelado
    /// </summary>
    public string? Estado { get; set; }

    public string? Promotor { get; set; }

    public string? Gestor { get; set; }

    public int? ClienteCod { get; set; }

    public string? Anulado { get; set; }

    public int Numdesembolso { get; set; }

    public string? Nombres { get; set; }

    public string? Apellidos { get; set; }

    public string? Nombrecompleto { get; set; }

    public string? Cedula { get; set; }

    public DateOnly? FechaVence { get; set; }

    public string Vencido { get; set; } = null!;

    public decimal? Saldo { get; set; }

    public int? CantPagos { get; set; }

    public string Sucursal { get; set; } = null!;

    public string Empresa { get; set; } = null!;

    public string Saneado { get; set; } = null!;

    /// <summary>
    /// 0=Nuevo\\\\\\\\n1=Represtamo (otro desembolso seguido del anterior)\\\\\\\\n2=Reactivacion (despues de 6 meses sin desembolsarle)
    /// </summary>
    public string? Condicion { get; set; }

    public string? Desembolsador { get; set; }

    /// <summary>
    /// codigo del desembolso combinado con la sucursal
    /// </summary>
    public string Codigo { get; set; } = null!;

    public string? FormaRecuperacion { get; set; }

    public decimal? Mora { get; set; }

    public string? Programa { get; set; }
}
