using System;
using System.Collections.Generic;

namespace Banca_Movil_API.Models;

public partial class Cliente
{
    public int Codcliente { get; set; }

    public string? Cedula { get; set; }

    public string? Nombres { get; set; }

    public string? Apellidos { get; set; }

    public string? Celular { get; set; }

    public string? Celular2 { get; set; }

    public string? Telefono { get; set; }

    public string? Telefono2 { get; set; }

    /// <summary>
    /// Numero de celular para enviar sms
    /// </summary>
    public string? CelularApp { get; set; }

    public string? Direccion { get; set; }

    /// <summary>
    /// Direccion del negocio
    /// </summary>
    public string? Direccion2 { get; set; }

    public string? Nombrecompleto { get; set; }

    public int? Sexo { get; set; }

    public string SucursalAlta { get; set; } = null!;

    /// <summary>
    /// Controlar la cantidad de desembolsos hechos a ese cliente, si al verificar los desembolsos de una fecha especifica el cliente tiene 1 en cant_desemb es nuevo, sino ya se le habia dado antes
    /// </summary>
    public int? CantDesemb { get; set; }

    /// <summary>
    /// Para conocer cuando canceló el ultimo desembolso y calcular el tiempo transcurrido
    /// </summary>
    public DateOnly? FechaUltDesembolso { get; set; }

    /// <summary>
    /// 1 Natural Nacional
    /// 2 Natural Extranjero
    /// 3 Juridica Nacional
    /// 4 Juridica Extranjera
    /// </summary>
    public int? IdTipoPersona { get; set; }

    /// <summary>
    /// 1 Cedula Nacional
    /// 2 Ruc Juridica
    /// 3 Cedula Residencia
    /// 4 Pasaporte nacional residente extranjero
    /// 5 Pasaporte extranjero 
    /// </summary>
    public int? IdTipoDocumento { get; set; }

    /// <summary>
    /// descripcion del tipo de documento
    /// </summary>
    public string? TipoDocumento { get; set; }

    public string? Nacionalidad { get; set; }

    public string? TipoPersona { get; set; }

    public string? Negocio { get; set; }

    /// <summary>
    /// 158 es nicaragua
    /// </summary>
    public int? IdPais { get; set; }

    public decimal? MontoGarantia { get; set; }

    /// <summary>
    /// Nombre completo
    /// </summary>
    public string? Fiador1 { get; set; }

    public string? CelFiador1 { get; set; }

    public string? DirFiador1 { get; set; }

    public int? IdActividadEconomica { get; set; }

    /// <summary>
    /// segun CONAMI
    /// </summary>
    public string? ActividadEconomica { get; set; }

    /// <summary>
    /// 1 Urbana\n2 Rural
    /// </summary>
    public int? IdTipoZona { get; set; }

    /// <summary>
    /// CAMBIAR A VARCHAR(8)
    /// </summary>
    public int? IdMunicipio { get; set; }

    public string? Municipio { get; set; }

    public string? Zona { get; set; }

    public string? Barrio { get; set; }

    public string? IdCedulaResidencia { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public string? Ventanilla { get; set; }

    /// <summary>
    /// monto total desembolsado historico
    /// </summary>
    public decimal? TotalDesembolsado { get; set; }

    /// <summary>
    /// Fecha inicial que cubre el seguro actual
    /// </summary>
    public DateOnly? FechainiSeguro { get; set; }

    /// <summary>
    /// Fecha final que cubre el seguro actual
    /// </summary>
    public DateOnly? FechafinSeguro { get; set; }

    public DateOnly? FechaEmisionCedula { get; set; }

    public DateOnly? FechaVencimientoCedula { get; set; }

    public string? PaisEmisorCedula { get; set; }

    public string? Apodo { get; set; }

    public string? Profesion { get; set; }

    public string? Ref1Nombres { get; set; }

    public string? Ref1Celular { get; set; }

    public string? Ref1Direccion { get; set; }

    public string? Ref1Parentesco { get; set; }

    public string? Ref1TiempoConocerlo { get; set; }

    public string? Ref2Nombres { get; set; }

    public string? Ref2Celular { get; set; }

    public string? Ref2Direccion { get; set; }

    public string? Ref2Parentesco { get; set; }

    public string? Ref2TiempoConocerlo { get; set; }

    public string? Conyuge { get; set; }

    public string? CelularConyuge { get; set; }

    public int? IdEstadoCivil { get; set; }

    public string? EstadoCivil { get; set; }

    public string? TiempoNegocio { get; set; }

    public string? DirNegocio { get; set; }

    public string? TipoLocalNegocio { get; set; }

    public string? FrecuenciaOtrosIngresos { get; set; }

    public bool? RecibeRemesas { get; set; }

    public decimal? MontoRemesa { get; set; }

    public string? FrecuenciaRemesa { get; set; }

    public decimal? AlimentacionMensual { get; set; }

    public decimal? Alquiler { get; set; }

    public decimal? Educacion { get; set; }

    public decimal? ServiciosBasicos { get; set; }

    public decimal? Imprevistos { get; set; }

    public decimal? OtrosGastos { get; set; }

    public decimal? CuotasOtrasDeudas { get; set; }

    public string? PersonaEnviaRemesa { get; set; }

    public string? BarrioNegocio { get; set; }

    public string? MunicipioNegocio { get; set; }

    public string? DireccionCobro { get; set; }

    public decimal? Ingresos { get; set; }

    public decimal? Compras { get; set; }

    public decimal? Gastos { get; set; }

    public decimal? Deudas { get; set; }

    public decimal? OtrosIngresos { get; set; }

    public decimal? Resultado { get; set; }

    public decimal? CapacidadPago { get; set; }

    public string? AntiguedadHogar { get; set; }

    /// <summary>
    /// Cantidad de personas que depende de el
    /// </summary>
    public int? CantDependientes { get; set; }

    public bool? CasaPropia { get; set; }

    /// <summary>
    /// Nombre del familiar que trabaje para la empresa que da el credito
    /// </summary>
    public string? FamiliarEmpresa { get; set; }

    public decimal? SaldoTotalCliente { get; set; }

    public string RubroPrincipal { get; set; } = null!;

    public int IdRubroPrincipal { get; set; }

    public string? Pep { get; set; }

    public string? Promotor { get; set; }
}
