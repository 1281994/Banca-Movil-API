using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Para registrar la balanza mensual
/// </summary>
public partial class CntBalanza
{
    public string Mes { get; set; } = null!;

    public string CtaContable { get; set; } = null!;

    public int IdMoneda { get; set; }

    public double SaldoInicial { get; set; }

    public double CreditosMes { get; set; }

    public double DebitosMes { get; set; }

    public double Saldo { get; set; }
}
