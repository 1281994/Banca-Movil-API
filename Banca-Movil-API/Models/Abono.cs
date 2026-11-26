using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

/// <summary>
/// Cabecera de los pagos
/// </summary>
public partial class Abono
{
    public Guid Idabono { get; set; }

    public DateOnly FechaPago { get; set; }

    public string? Recaudador { get; set; }

    /// <summary>
    /// Monto pagado total
    /// </summary>
    public decimal? Monto { get; set; }

    /// <summary>
    /// principal recuperado
    /// </summary>
    public decimal? Pp { get; set; }

    /// <summary>
    /// intereses recuperados
    /// </summary>
    public decimal? Intereses { get; set; }

    /// <summary>
    /// mora total recuperada
    /// </summary>
    public decimal? Mora { get; set; }

    /// <summary>
    /// Cuanto de la mora total recuperada era mora pendiente, para hacer la reversion
    /// </summary>
    public decimal? MoraPend { get; set; }

    public decimal? Mantenimiento { get; set; }

    public decimal? Capacitacion { get; set; }

    public decimal? Seguro { get; set; }

    public decimal? Gastosadmin { get; set; }

    /// <summary>
    /// Para cuando se cobre de mas, ctvs
    /// </summary>
    public decimal? OtrosIngresos { get; set; }

    public string? Anulado { get; set; }

    public int Codabono { get; set; }

    public string? Pagos { get; set; }

    public int Codcliente { get; set; }

    public Guid DesembolsoId { get; set; }

    public DateTime? FechaAnulado { get; set; }

    /// <summary>
    /// lo que se traslada a mora pendiente, despues de cobrar mora
    /// </summary>
    public decimal? NuevaMoraPend { get; set; }

    /// <summary>
    /// NORMAL= CP (creditos personales), L (limay) y numeros\nSaneados = N\nNotas = N
    /// </summary>
    public string? Tipo { get; set; }

    public string? UsuarioRegistra { get; set; }

    public string? UsuarioAnula { get; set; }

    public string? Doc { get; set; }

    public string Sucursal { get; set; } = null!;

    public DateTime? FechaRegistro { get; set; }

    public DateTime? UltModificacion { get; set; }

    /// <summary>
    /// CORRIENTE, VENCIDA, SANEADA, PRORROGADA, REESTRUCTURADA
    /// </summary>
    public string? SituacionCartera { get; set; }

    /// <summary>
    /// dias de vencido o pago de adelantado
    /// vencidos positivo, adelantado negativo
    /// </summary>
    public int? Dias { get; set; }

    /// <summary>
    /// Concepto del abono
    /// </summary>
    public string? Concepto { get; set; }

    /// <summary>
    /// el id del recibo del sms
    /// </summary>
    public int? IdReciboAmbulante { get; set; }

    public decimal? Tc { get; set; }

    /// <summary>
    /// 1 efectivo
    /// 2 cheque
    /// 3 deposito
    /// 4 transferencia
    /// </summary>
    public int? IdFormaPago { get; set; }

    /// <summary>
    /// 1 sucursal
    /// 2 recolector
    /// 3 deposito
    /// 4 cheque
    /// 5 transferencia
    /// 6 agente
    /// </summary>
    public int? IdTipoLugar { get; set; }
}
