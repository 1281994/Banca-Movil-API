using System;
using System.Collections.Generic;
using Banca_Movil_API.Models;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Banca_Movil_API.Context;

public partial class ActualCoreBoroContext : DbContext
{
    public ActualCoreBoroContext()
    {
    }

    public ActualCoreBoroContext(DbContextOptions<ActualCoreBoroContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Abono> Abonos { get; set; }

    public virtual DbSet<AbonoHist> AbonoHists { get; set; }

    public virtual DbSet<AbonoTmp> AbonoTmps { get; set; }

    public virtual DbSet<ActividadEconomica> ActividadEconomicas { get; set; }

    public virtual DbSet<ActividadEconomicaV1> ActividadEconomicaV1s { get; set; }

    public virtual DbSet<AgrupacionCredito> AgrupacionCreditos { get; set; }

    public virtual DbSet<Analistum> Analista { get; set; }

    public virtual DbSet<AuthPerfil> AuthPerfils { get; set; }

    public virtual DbSet<AuthRole> AuthRoles { get; set; }

    public virtual DbSet<AuthUser> AuthUsers { get; set; }

    public virtual DbSet<AuthUsersinrole> AuthUsersinroles { get; set; }

    public virtual DbSet<AuxCondicion> AuxCondicions { get; set; }

    public virtual DbSet<AuxLogRecibosAmbulante> AuxLogRecibosAmbulantes { get; set; }

    public virtual DbSet<AuxRecibosAmbulante> AuxRecibosAmbulantes { get; set; }

    public virtual DbSet<BeneficiarioSeguro> BeneficiarioSeguros { get; set; }

    public virtual DbSet<BeneficiariosSeguroCliente> BeneficiariosSeguroClientes { get; set; }

    public virtual DbSet<CalendarioFeriado> CalendarioFeriados { get; set; }

    public virtual DbSet<CapacidadPago> CapacidadPagos { get; set; }

    public virtual DbSet<CategoriasEvaluacion> CategoriasEvaluacions { get; set; }

    public virtual DbSet<Ciudad> Ciudads { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<CntBalanza> CntBalanzas { get; set; }

    public virtual DbSet<CorteCartera> CorteCarteras { get; set; }

    public virtual DbSet<CriteriosEvaluacion> CriteriosEvaluacions { get; set; }

    public virtual DbSet<CuotaMe> CuotaMes { get; set; }

    public virtual DbSet<CuotaTmp> CuotaTmps { get; set; }

    public virtual DbSet<CuotaTmp2> CuotaTmp2s { get; set; }

    public virtual DbSet<Cuotum> Cuota { get; set; }

    public virtual DbSet<Desembolso> Desembolsos { get; set; }

    public virtual DbSet<DesembolsoTmp> DesembolsoTmps { get; set; }

    public virtual DbSet<DestinoCredito> DestinoCreditos { get; set; }

    public virtual DbSet<DiaTrabajo> DiaTrabajos { get; set; }

    public virtual DbSet<Empresa> Empresas { get; set; }

    public virtual DbSet<Entrada> Entradas { get; set; }

    public virtual DbSet<EstadoCivil> EstadoCivils { get; set; }

    public virtual DbSet<Feriado> Feriados { get; set; }

    public virtual DbSet<Fiador> Fiadors { get; set; }

    public virtual DbSet<FormaRecuperacion> FormaRecuperacions { get; set; }

    public virtual DbSet<Garantium> Garantia { get; set; }

    public virtual DbSet<MesPagado> MesPagados { get; set; }

    public virtual DbSet<ModalidadCredito> ModalidadCreditos { get; set; }

    public virtual DbSet<Municipio> Municipios { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<PagoHist> PagoHists { get; set; }

    public virtual DbSet<Paise> Paises { get; set; }

    public virtual DbSet<Periodo> Periodos { get; set; }

    public virtual DbSet<PlanPago> PlanPagos { get; set; }

    public virtual DbSet<Programa> Programas { get; set; }

    public virtual DbSet<Provisione> Provisiones { get; set; }

    public virtual DbSet<Provisiones1> Provisiones1s { get; set; }

    public virtual DbSet<ProvisionesPersonal> ProvisionesPersonals { get; set; }

    public virtual DbSet<Prueba> Pruebas { get; set; }

    public virtual DbSet<RangosEvaluacion> RangosEvaluacions { get; set; }

    public virtual DbSet<Rubro> Rubros { get; set; }

    public virtual DbSet<SaldosCartera> SaldosCarteras { get; set; }

    public virtual DbSet<Salida> Salidas { get; set; }

    public virtual DbSet<Saneado> Saneados { get; set; }

    public virtual DbSet<SectorEconomico> SectorEconomicos { get; set; }

    public virtual DbSet<SequelizeMetum> SequelizeMeta { get; set; }

    public virtual DbSet<SituacionCredito> SituacionCreditos { get; set; }

    public virtual DbSet<Solicitud> Solicituds { get; set; }

    public virtual DbSet<Sucursal> Sucursals { get; set; }

    public virtual DbSet<SucursalUsuario> SucursalUsuarios { get; set; }

    public virtual DbSet<Tcambio> Tcambios { get; set; }

    public virtual DbSet<TempCuotasCorte> TempCuotasCortes { get; set; }

    public virtual DbSet<TipoDocumento> TipoDocumentos { get; set; }

    public virtual DbSet<TipoGarantium> TipoGarantia { get; set; }

    public virtual DbSet<TipoPersona> TipoPersonas { get; set; }

    public virtual DbSet<TmpAbono> TmpAbonos { get; set; }

    public virtual DbSet<Trabajo> Trabajos { get; set; }

    public virtual DbSet<Vencido> Vencidos { get; set; }

    public virtual DbSet<Ventanilla> Ventanillas { get; set; }

    public virtual DbSet<Vwabono> Vwabonos { get; set; }

    public virtual DbSet<Vwabonosr> Vwabonosrs { get; set; }

    public virtual DbSet<VwabonosrEsteli> VwabonosrEstelis { get; set; }

    public virtual DbSet<VwcarteraGestor> VwcarteraGestors { get; set; }

    public virtual DbSet<VwclientesInactivo> VwclientesInactivos { get; set; }

    public virtual DbSet<Vwcontrolcobrostemp> Vwcontrolcobrostemps { get; set; }

    public virtual DbSet<Vwcuota> Vwcuotas { get; set; }

    public virtual DbSet<Vwdesembolso> Vwdesembolsos { get; set; }

    public virtual DbSet<VwdesembolsosEsteli> VwdesembolsosEstelis { get; set; }

    public virtual DbSet<VwdesembolsosSistema> VwdesembolsosSistemas { get; set; }

    public virtual DbSet<VwdiaTrabajo> VwdiaTrabajos { get; set; }

    public virtual DbSet<Vwestadocuentum> Vwestadocuenta { get; set; }

    public virtual DbSet<VwiccCartera> VwiccCarteras { get; set; }

    public virtual DbSet<VwlistaCorte> VwlistaCortes { get; set; }

    public virtual DbSet<Vwmicroseguro> Vwmicroseguros { get; set; }

    public virtual DbSet<Vwpago> Vwpagos { get; set; }

    public virtual DbSet<VwsaldosCartera> VwsaldosCarteras { get; set; }

    public virtual DbSet<Vwtienepago> Vwtienepagos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // La conexión se configura desde DI en Program.cs.
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("latin1_swedish_ci")
            .HasCharSet("latin1");

        modelBuilder.Entity<Abono>(entity =>
        {
            entity.HasKey(e => new { e.Codabono, e.Sucursal })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("abono", tb => tb.HasComment("Cabecera de los pagos"))
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Doc, "doc");

            entity.HasIndex(e => e.FechaPago, "fecha");

            entity.HasIndex(e => e.Idabono, "fkidabono");

            entity.HasIndex(e => new { e.DesembolsoId, e.Codcliente }, "fkiddesemb");

            entity.HasIndex(e => e.Tipo, "fktipo");

            entity.HasIndex(e => e.Anulado, "inanul");

            entity.Property(e => e.Codabono)
                .HasColumnType("int(11)")
                .HasColumnName("codabono");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal");
            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("capacitacion");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Concepto)
                .HasMaxLength(60)
                .HasComment("Concepto del abono")
                .HasColumnName("concepto");
            entity.Property(e => e.DesembolsoId).HasColumnName("desembolso_id");
            entity.Property(e => e.Dias)
                .HasComment("dias de vencido o pago de adelantado\nvencidos positivo, adelantado negativo")
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.Doc)
                .HasMaxLength(45)
                .HasColumnName("doc");
            entity.Property(e => e.FechaAnulado)
                .HasColumnType("datetime")
                .HasColumnName("fecha_anulado");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("gastosadmin");
            entity.Property(e => e.IdFormaPago)
                .HasDefaultValueSql("'1'")
                .HasComment("1 efectivo\n2 cheque\n3 deposito\n4 transferencia")
                .HasColumnType("int(11)")
                .HasColumnName("id_forma_pago");
            entity.Property(e => e.IdReciboAmbulante)
                .HasComment("el id del recibo del sms")
                .HasColumnType("int(11)")
                .HasColumnName("id_recibo_ambulante");
            entity.Property(e => e.IdTipoLugar)
                .HasDefaultValueSql("'2'")
                .HasComment("1 sucursal\n2 recolector\n3 deposito\n4 cheque\n5 transferencia\n6 agente")
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_lugar");
            entity.Property(e => e.Idabono).HasColumnName("idabono");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("intereses recuperados")
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Monto pagado total")
                .HasColumnName("monto");
            entity.Property(e => e.Mora)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("mora total recuperada")
                .HasColumnName("mora");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Cuanto de la mora total recuperada era mora pendiente, para hacer la reversion")
                .HasColumnName("mora_pend");
            entity.Property(e => e.NuevaMoraPend)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("lo que se traslada a mora pendiente, despues de cobrar mora")
                .HasColumnName("nueva_mora_pend");
            entity.Property(e => e.OtrosIngresos)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Para cuando se cobre de mas, ctvs")
                .HasColumnName("otros_ingresos");
            entity.Property(e => e.Pagos)
                .HasColumnType("text")
                .HasColumnName("pagos");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("principal recuperado")
                .HasColumnName("pp");
            entity.Property(e => e.Recaudador)
                .HasMaxLength(45)
                .HasColumnName("recaudador");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
            entity.Property(e => e.SituacionCartera)
                .HasMaxLength(45)
                .HasComment("CORRIENTE, VENCIDA, SANEADA, PRORROGADA, REESTRUCTURADA")
                .HasColumnName("situacion_cartera");
            entity.Property(e => e.Tc)
                .HasPrecision(6, 4)
                .HasDefaultValueSql("'0.0000'")
                .HasColumnName("tc");
            entity.Property(e => e.Tipo)
                .HasDefaultValueSql("'NORMAL'")
                .HasComment("NORMAL= CP (creditos personales), L (limay) y numeros\\nSaneados = N\\nNotas = N")
                .HasColumnType("enum('NORMAL','SANEADO','NOTA')")
                .HasColumnName("tipo");
            entity.Property(e => e.UltModificacion)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("ult_modificacion");
            entity.Property(e => e.UsuarioAnula)
                .HasMaxLength(45)
                .HasColumnName("usuario_anula");
            entity.Property(e => e.UsuarioRegistra)
                .HasMaxLength(45)
                .HasColumnName("usuario_registra");
        });

        modelBuilder.Entity<AbonoHist>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("abono_hist");

            entity.Property(e => e.Anulado)
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.Codabono)
                .HasColumnType("int(11)")
                .HasColumnName("codabono");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Concepto)
                .HasMaxLength(60)
                .HasComment("Concepto del abono")
                .HasColumnName("concepto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.DesembolsoId)
                .HasColumnName("desembolso_id")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Dias)
                .HasComment("dias de vencido o pago de adelantado\nvencidos positivo, adelantado negativo")
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.Doc)
                .HasMaxLength(45)
                .HasColumnName("doc")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.FechaAnulado)
                .HasColumnType("datetime")
                .HasColumnName("fecha_anulado");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.IdFormaPago)
                .HasDefaultValueSql("'1'")
                .HasColumnType("int(11)")
                .HasColumnName("id_forma_pago");
            entity.Property(e => e.IdReciboAmbulante)
                .HasComment("el id del recibo del sms")
                .HasColumnType("int(11)")
                .HasColumnName("id_recibo_ambulante");
            entity.Property(e => e.IdTipoLugar)
                .HasDefaultValueSql("'1'")
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_lugar");
            entity.Property(e => e.Idabono)
                .HasColumnName("idabono")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasComment("intereses recuperados")
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasComment("Monto pagado total")
                .HasColumnName("monto");
            entity.Property(e => e.Mora)
                .HasPrecision(10, 2)
                .HasComment("mora total recuperada")
                .HasColumnName("mora");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasComment("Cuanto de la mora total recuperada era mora pendiente, para hacer la reversion")
                .HasColumnName("mora_pend");
            entity.Property(e => e.NuevaMoraPend)
                .HasPrecision(10, 2)
                .HasComment("lo que se traslada a mora pendiente, despues de cobrar mora")
                .HasColumnName("nueva_mora_pend");
            entity.Property(e => e.Pagos)
                .HasColumnType("text")
                .HasColumnName("pagos")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasComment("principal recuperado")
                .HasColumnName("pp");
            entity.Property(e => e.Recaudador)
                .HasMaxLength(45)
                .HasColumnName("recaudador")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
            entity.Property(e => e.SituacionCartera)
                .HasMaxLength(45)
                .HasComment("CORRIENTE, VENCIDA, SANEADA, PRORROGADA, REESTRUCTURADA")
                .HasColumnName("situacion_cartera")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Tc)
                .HasPrecision(6, 4)
                .HasDefaultValueSql("'0.0000'")
                .HasColumnName("tc");
            entity.Property(e => e.Tipo)
                .HasDefaultValueSql("'NORMAL'")
                .HasComment("NORMAL= CP (creditos personales), L (limay) y numeros\\nSaneados = N\\nNotas = N")
                .HasColumnType("enum('NORMAL','SANEADO','NOTA')")
                .HasColumnName("tipo")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.UltModificacion)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("ult_modificacion");
            entity.Property(e => e.UsuarioAnula)
                .HasMaxLength(45)
                .HasColumnName("usuario_anula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.UsuarioRegistra)
                .HasMaxLength(45)
                .HasColumnName("usuario_registra")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
        });

        modelBuilder.Entity<AbonoTmp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("abono_tmp");

            entity.Property(e => e.Anulado)
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.Codabono)
                .HasColumnType("int(11)")
                .HasColumnName("codabono");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Concepto)
                .HasMaxLength(60)
                .HasComment("Concepto del abono")
                .HasColumnName("concepto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.DesembolsoId)
                .HasColumnName("desembolso_id")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Dias)
                .HasComment("dias de vencido o pago de adelantado\nvencidos positivo, adelantado negativo")
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.Doc)
                .HasMaxLength(45)
                .HasColumnName("doc")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.FechaAnulado)
                .HasColumnType("datetime")
                .HasColumnName("fecha_anulado");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.IdReciboAmbulante)
                .HasComment("el id del recibo del sms")
                .HasColumnType("int(11)")
                .HasColumnName("id_recibo_ambulante");
            entity.Property(e => e.Idabono)
                .HasColumnName("idabono")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasComment("intereses recuperados")
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasComment("Monto pagado total")
                .HasColumnName("monto");
            entity.Property(e => e.Mora)
                .HasPrecision(10, 2)
                .HasComment("mora total recuperada")
                .HasColumnName("mora");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasComment("Cuanto de la mora total recuperada era mora pendiente, para hacer la reversion")
                .HasColumnName("mora_pend");
            entity.Property(e => e.NuevaMoraPend)
                .HasPrecision(10, 2)
                .HasComment("lo que se traslada a mora pendiente, despues de cobrar mora")
                .HasColumnName("nueva_mora_pend");
            entity.Property(e => e.Pagos)
                .HasColumnType("text")
                .HasColumnName("pagos")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasComment("principal recuperado")
                .HasColumnName("pp");
            entity.Property(e => e.Recaudador)
                .HasMaxLength(45)
                .HasColumnName("recaudador")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
            entity.Property(e => e.SituacionCartera)
                .HasMaxLength(45)
                .HasComment("CORRIENTE, VENCIDA, SANEADA, PRORROGADA, REESTRUCTURADA")
                .HasColumnName("situacion_cartera")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Tipo)
                .HasDefaultValueSql("'NORMAL'")
                .HasComment("NORMAL= CP (creditos personales), L (limay) y numeros\\nSaneados = N\\nNotas = N")
                .HasColumnType("enum('NORMAL','SANEADO','NOTA')")
                .HasColumnName("tipo")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.UltModificacion)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("ult_modificacion");
            entity.Property(e => e.UsuarioAnula)
                .HasMaxLength(45)
                .HasColumnName("usuario_anula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.UsuarioRegistra)
                .HasMaxLength(45)
                .HasColumnName("usuario_registra")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
        });

        modelBuilder.Entity<ActividadEconomica>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("actividad_economica");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.DescGeneral)
                .HasMaxLength(200)
                .HasColumnName("desc_general");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nivel)
                .HasComment("PAra identificar el nive. y si se puede asignar o no al cliente")
                .HasColumnType("int(11)")
                .HasColumnName("nivel");
        });

        modelBuilder.Entity<ActividadEconomicaV1>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("actividad_economica_v1", tb => tb.HasComment("Primera version de las actividades economicas conami"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<AgrupacionCredito>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("agrupacion_credito", tb => tb.HasComment("Tabla auxiliar de conami, para la agrupacion de creditos"));

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<Analistum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("analista", tb => tb.HasComment("TAbla de promotores"));

            entity.HasIndex(e => e.Alias, "alias");

            entity.HasIndex(e => e.Sucursal, "ind_sucursal");

            entity.Property(e => e.Id)
                .HasMaxLength(16)
                .HasComment("cedula")
                .HasColumnName("id");
            entity.Property(e => e.Alias)
                .HasMaxLength(45)
                .HasComment("campo temporal para ligar con conami y desembolsos")
                .HasColumnName("alias");
            entity.Property(e => e.Cargo)
                .HasMaxLength(45)
                .HasColumnName("cargo");
            entity.Property(e => e.CedulaAnalista)
                .HasMaxLength(16)
                .HasDefaultValueSql("'0'")
                .HasColumnName("cedula_analista");
            entity.Property(e => e.CelAsignado)
                .HasMaxLength(45)
                .HasComment("Celular asignado para cobrar")
                .HasColumnName("cel_asignado");
            entity.Property(e => e.Cobrador)
                .HasMaxLength(45)
                .HasComment("Cobrador asignado temporal o permanente a la cartera del gestor")
                .HasColumnName("cobrador");
            entity.Property(e => e.Estado)
                .HasMaxLength(45)
                .HasDefaultValueSql("'ACTIVO'")
                .HasComment("ACTIVO, INACTIVO")
                .HasColumnName("estado");
            entity.Property(e => e.Genero)
                .HasComment("Segun conami\\n0 NA\\n1 Femenino\\n2 Masculino")
                .HasColumnType("int(11)")
                .HasColumnName("genero");
            entity.Property(e => e.IdTipoDocumento)
                .HasDefaultValueSql("'1'")
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_documento");
            entity.Property(e => e.Iduser)
                .HasComment("id de usuario asignado")
                .HasColumnType("int(11)")
                .HasColumnName("iduser");
            entity.Property(e => e.Nombre)
                .HasMaxLength(45)
                .HasColumnName("nombre");
            entity.Property(e => e.SePuedeAsignar)
                .HasDefaultValueSql("'1'")
                .HasComment("PAra determinar si se puede usar para asignarlo a una cartera, tambien para la busqueda de promotores")
                .HasColumnName("se_puede_asignar");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal");
        });

        modelBuilder.Entity<AuthPerfil>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("auth_perfil", tb => tb.HasComment("Crear un perfil de usuario"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");

            entity.HasMany(d => d.Roles).WithMany(p => p.Perfils)
                .UsingEntity<Dictionary<string, object>>(
                    "AuthRolesinperfil",
                    r => r.HasOne<AuthRole>().WithMany()
                        .HasForeignKey("Roleid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("rolepk"),
                    l => l.HasOne<AuthPerfil>().WithMany()
                        .HasForeignKey("Perfilid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("perfilpk"),
                    j =>
                    {
                        j.HasKey("Perfilid", "Roleid")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("auth_rolesinperfil", tb => tb.HasComment("Roles que pertenecen al perfil"));
                        j.HasIndex(new[] { "Roleid" }, "rolepk_idx");
                        j.IndexerProperty<int>("Perfilid")
                            .HasColumnType("int(11)")
                            .HasColumnName("perfilid");
                        j.IndexerProperty<int>("Roleid")
                            .HasColumnType("int(11)")
                            .HasColumnName("roleid");
                    });
        });

        modelBuilder.Entity<AuthRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("auth_roles")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<AuthUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("auth_users", tb => tb.HasComment("Nueva forma de usuarios"))
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Alias)
                .HasMaxLength(45)
                .HasColumnName("alias");
            entity.Property(e => e.Creationdate)
                .HasColumnType("datetime")
                .HasColumnName("creationdate");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.Islockedout).HasColumnName("islockedout");
            entity.Property(e => e.Password)
                .HasMaxLength(128)
                .HasColumnName("password");
            entity.Property(e => e.Passwordkey)
                .HasMaxLength(32)
                .IsFixedLength()
                .HasColumnName("passwordkey");
            entity.Property(e => e.SucursalBase)
                .HasMaxLength(45)
                .HasComment("sucursal base del usuario, aunque pueda tener asignadas varias")
                .HasColumnName("sucursal_base");
            entity.Property(e => e.Usuario)
                .HasMaxLength(45)
                .HasColumnName("usuario");
        });

        modelBuilder.Entity<AuthUsersinrole>(entity =>
        {
            entity.HasKey(e => new { e.Userid, e.Roleid })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("auth_usersinroles")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.Userid)
                .HasColumnType("int(11)")
                .HasColumnName("userid");
            entity.Property(e => e.Roleid)
                .HasColumnType("int(11)")
                .HasColumnName("roleid");
        });

        modelBuilder.Entity<AuxCondicion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("aux_condicion", tb => tb.HasComment("Tabla auxiliar para rangos de condicion de desembolso"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
            entity.Property(e => e.MaxDias)
                .HasColumnType("int(11)")
                .HasColumnName("max_dias");
            entity.Property(e => e.MinDias)
                .HasColumnType("int(11)")
                .HasColumnName("min_dias");
            entity.Property(e => e.Tipo)
                .HasMaxLength(45)
                .HasComment("N=NUEVO\nRP=REPRESTAMO\nRA=REACTIVACION")
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<AuxLogRecibosAmbulante>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("aux_log_recibos_ambulantes", tb => tb.HasComment("Tabla de errores de recibos ambulantes"));

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Error)
                .HasMaxLength(45)
                .HasColumnName("error");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("fecha");
            entity.Property(e => e.Leido)
                .HasMaxLength(2)
                .HasDefaultValueSql("'NO'")
                .IsFixedLength()
                .HasColumnName("leido");
            entity.Property(e => e.Sms)
                .HasMaxLength(45)
                .HasColumnName("sms");
        });

        modelBuilder.Entity<AuxRecibosAmbulante>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("aux_recibos_ambulantes", tb => tb.HasComment("Tabla para almacenar los recibos ambulantes de los cobradores por dia"));

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Aplicado)
                .HasDefaultValueSql("'0'")
                .HasComment("indica si el recibo ya se aplicó al credito")
                .HasColumnName("aplicado");
            entity.Property(e => e.Arqueado).HasColumnName("arqueado");
            entity.Property(e => e.CelularCobra)
                .HasMaxLength(45)
                .HasComment("Celular con el que se realizó el cobro")
                .HasColumnName("celular_cobra");
            entity.Property(e => e.Cobrador)
                .HasMaxLength(45)
                .HasColumnName("cobrador");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Codigo)
                .HasMaxLength(45)
                .HasComment("codigo generado en la app")
                .HasColumnName("codigo");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.FechaArqueo).HasColumnName("fecha_arqueo");
            entity.Property(e => e.FechaIngreso)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("fecha_ingreso");
            entity.Property(e => e.Lat)
                .HasMaxLength(45)
                .HasComment("latitud")
                .HasColumnName("lat");
            entity.Property(e => e.Lon)
                .HasMaxLength(45)
                .HasComment("longitud")
                .HasColumnName("lon");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasColumnName("monto");
            entity.Property(e => e.NoDoc)
                .HasMaxLength(45)
                .HasColumnName("no_doc");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
            entity.Property(e => e.UsuarioArquea)
                .HasMaxLength(45)
                .HasColumnName("usuario_arquea");
        });

        modelBuilder.Entity<BeneficiarioSeguro>(entity =>
        {
            entity.HasKey(e => new { e.DesembolsoId, e.Tipo })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("beneficiario_seguro", tb => tb.HasComment("Lista de beneficiarios"))
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.DesembolsoId)
                .HasColumnName("desembolso_id")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.Tipo)
                .HasMaxLength(45)
                .HasComment("TITULAR\nHIJO\nHIJA\nCONYUGE")
                .HasColumnName("tipo")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos");
            entity.Property(e => e.CedulaBeneficiario)
                .HasMaxLength(16)
                .HasColumnName("cedula_beneficiario")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.FechaNacimiento)
                .HasMaxLength(10)
                .HasColumnName("fecha_nacimiento");
            entity.Property(e => e.FechaRegistro)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(45)
                .HasColumnName("observaciones")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.Parentesco)
                .HasMaxLength(45)
                .HasComment("MADRE\nHIJO\nHIJA\nSOBRINO")
                .HasColumnName("parentesco")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.Telefono)
                .HasMaxLength(45)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<BeneficiariosSeguroCliente>(entity =>
        {
            entity.HasKey(e => new { e.CedulaCliente, e.Tipo })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("beneficiarios_seguro_cliente", tb => tb.HasComment("Lista de beneficiarios"))
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.CedulaCliente)
                .HasMaxLength(16)
                .HasColumnName("cedula_cliente")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.Tipo)
                .HasMaxLength(45)
                .HasComment("TITULAR\nHIJO\nHIJA\nCONYUGE")
                .HasColumnName("tipo")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos");
            entity.Property(e => e.CedulaBeneficiario)
                .HasMaxLength(16)
                .HasColumnName("cedula_beneficiario")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.FechaNacimiento)
                .HasMaxLength(10)
                .HasColumnName("fecha_nacimiento");
            entity.Property(e => e.FechaRegistro)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(45)
                .HasColumnName("observaciones")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.Parentesco)
                .HasMaxLength(45)
                .HasComment("MADRE\nHIJO\nHIJA\nSOBRINO")
                .HasColumnName("parentesco")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.Telefono)
                .HasMaxLength(45)
                .HasColumnName("telefono");
            entity.Property(e => e.Tipopersona)
                .HasMaxLength(1)
                .HasDefaultValueSql("'N'")
                .IsFixedLength()
                .HasComment("Nacional\nExtrangero")
                .HasColumnName("tipopersona");
        });

        modelBuilder.Entity<CalendarioFeriado>(entity =>
        {
            entity.HasKey(e => e.Fecha).HasName("PRIMARY");

            entity.ToTable("calendario_feriados", tb => tb.HasComment("lista de dias feriados"));

            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'1'")
                .HasComment("1 activo\n0 no activo")
                .HasColumnType("int(11)")
                .HasColumnName("estado");
        });

        modelBuilder.Entity<CapacidadPago>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("capacidad_pago");

            entity.HasIndex(e => e.ClienteCod, "FKcapcacidadCliente_idx");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.ClienteCod)
                .HasColumnType("int(11)")
                .HasColumnName("cliente_cod");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.Tipo)
                .HasColumnType("enum('INGRESO','EGRESO')")
                .HasColumnName("tipo");
            entity.Property(e => e.Valor)
                .HasPrecision(10, 2)
                .HasColumnName("valor");
        });

        modelBuilder.Entity<CategoriasEvaluacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("categorias_evaluacion");

            entity.HasIndex(e => e.CriterioId, "categorias_evaluacion_ibfk_1");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.CriterioId)
                .HasColumnType("int(11)")
                .HasColumnName("criterio_id");
            entity.Property(e => e.IdRef)
                .HasColumnType("int(11)")
                .HasColumnName("id_ref");
            entity.Property(e => e.Maximo)
                .HasPrecision(10, 2)
                .HasColumnName("maximo");
            entity.Property(e => e.Minimo)
                .HasPrecision(10, 2)
                .HasColumnName("minimo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Valor)
                .HasColumnType("int(11)")
                .HasColumnName("valor");

            entity.HasOne(d => d.Criterio).WithMany(p => p.CategoriasEvaluacions)
                .HasForeignKey(d => d.CriterioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("categorias_evaluacion_ibfk_1");
        });

        modelBuilder.Entity<Ciudad>(entity =>
        {
            entity.HasKey(e => e.Idciudad).HasName("PRIMARY");

            entity.ToTable("ciudad", tb => tb.HasComment("Lista de ciudades a trabajar"));

            entity.Property(e => e.Idciudad)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("idciudad");
            entity.Property(e => e.Ciudad1)
                .HasMaxLength(45)
                .HasColumnName("ciudad");
            entity.Property(e => e.Departamento)
                .HasMaxLength(2)
                .HasColumnName("departamento");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => new { e.Codcliente, e.SucursalAlta })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("cliente")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.SucursalAlta)
                .HasMaxLength(45)
                .HasColumnName("sucursal_alta");
            entity.Property(e => e.ActividadEconomica)
                .HasMaxLength(200)
                .HasComment("segun CONAMI")
                .HasColumnName("actividad_economica");
            entity.Property(e => e.AlimentacionMensual)
                .HasPrecision(10, 2)
                .HasColumnName("alimentacion_mensual");
            entity.Property(e => e.Alquiler)
                .HasPrecision(10, 2)
                .HasColumnName("alquiler");
            entity.Property(e => e.AntiguedadHogar)
                .HasMaxLength(45)
                .HasColumnName("antiguedad_hogar");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos");
            entity.Property(e => e.Apodo)
                .HasMaxLength(45)
                .HasColumnName("apodo");
            entity.Property(e => e.Barrio)
                .HasMaxLength(45)
                .HasColumnName("barrio");
            entity.Property(e => e.BarrioNegocio)
                .HasMaxLength(45)
                .HasColumnName("barrio_negocio");
            entity.Property(e => e.CantDependientes)
                .HasComment("Cantidad de personas que depende de el")
                .HasColumnType("int(11)")
                .HasColumnName("cant_dependientes");
            entity.Property(e => e.CantDesemb)
                .HasDefaultValueSql("'0'")
                .HasComment("Controlar la cantidad de desembolsos hechos a ese cliente, si al verificar los desembolsos de una fecha especifica el cliente tiene 1 en cant_desemb es nuevo, sino ya se le habia dado antes")
                .HasColumnType("int(11)")
                .HasColumnName("cant_desemb");
            entity.Property(e => e.CapacidadPago)
                .HasPrecision(10, 2)
                .HasColumnName("capacidad_pago");
            entity.Property(e => e.CasaPropia).HasColumnName("casa_propia");
            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula");
            entity.Property(e => e.CelFiador1)
                .HasMaxLength(9)
                .HasColumnName("cel_fiador1");
            entity.Property(e => e.Celular)
                .HasMaxLength(9)
                .HasColumnName("celular");
            entity.Property(e => e.Celular2)
                .HasMaxLength(9)
                .HasColumnName("celular2");
            entity.Property(e => e.CelularApp)
                .HasMaxLength(9)
                .HasComment("Numero de celular para enviar sms")
                .HasColumnName("celular_app");
            entity.Property(e => e.CelularConyuge)
                .HasMaxLength(45)
                .HasColumnName("celular_conyuge");
            entity.Property(e => e.Compras)
                .HasPrecision(10, 2)
                .HasColumnName("compras");
            entity.Property(e => e.Conyuge)
                .HasMaxLength(45)
                .HasColumnName("conyuge");
            entity.Property(e => e.CuotasOtrasDeudas)
                .HasPrecision(10, 2)
                .HasColumnName("cuotas_otras_deudas");
            entity.Property(e => e.Deudas)
                .HasPrecision(10, 2)
                .HasColumnName("deudas");
            entity.Property(e => e.DirFiador1)
                .HasMaxLength(150)
                .HasColumnName("dir_fiador1");
            entity.Property(e => e.DirNegocio)
                .HasMaxLength(90)
                .HasColumnName("dir_negocio");
            entity.Property(e => e.Direccion)
                .HasMaxLength(150)
                .HasColumnName("direccion");
            entity.Property(e => e.Direccion2)
                .HasMaxLength(150)
                .HasComment("Direccion del negocio")
                .HasColumnName("direccion2");
            entity.Property(e => e.DireccionCobro)
                .HasDefaultValueSql("'DOMICILIO'")
                .HasColumnType("enum('DOMICILIO','NEGOCIO')")
                .HasColumnName("direccion_cobro");
            entity.Property(e => e.Educacion)
                .HasPrecision(10, 2)
                .HasColumnName("educacion");
            entity.Property(e => e.EstadoCivil)
                .HasMaxLength(45)
                .HasColumnName("estado_civil");
            entity.Property(e => e.FamiliarEmpresa)
                .HasMaxLength(60)
                .HasComment("Nombre del familiar que trabaje para la empresa que da el credito")
                .HasColumnName("familiar_empresa");
            entity.Property(e => e.FechaEmisionCedula).HasColumnName("fecha_emision_cedula");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.FechaUltDesembolso)
                .HasComment("Para conocer cuando canceló el ultimo desembolso y calcular el tiempo transcurrido")
                .HasColumnName("fecha_ult_desembolso");
            entity.Property(e => e.FechaVencimientoCedula).HasColumnName("fecha_vencimiento_cedula");
            entity.Property(e => e.FechafinSeguro)
                .HasDefaultValueSql("'1900-01-01'")
                .HasComment("Fecha final que cubre el seguro actual")
                .HasColumnName("fechafin_seguro");
            entity.Property(e => e.FechainiSeguro)
                .HasDefaultValueSql("'1900-01-01'")
                .HasComment("Fecha inicial que cubre el seguro actual")
                .HasColumnName("fechaini_seguro");
            entity.Property(e => e.Fiador1)
                .HasMaxLength(100)
                .HasComment("Nombre completo")
                .HasColumnName("fiador1");
            entity.Property(e => e.FrecuenciaOtrosIngresos)
                .HasMaxLength(45)
                .HasColumnName("frecuencia_otros_ingresos");
            entity.Property(e => e.FrecuenciaRemesa)
                .HasMaxLength(45)
                .HasColumnName("frecuencia_remesa");
            entity.Property(e => e.Gastos)
                .HasPrecision(10, 2)
                .HasColumnName("gastos");
            entity.Property(e => e.IdActividadEconomica)
                .HasColumnType("int(11)")
                .HasColumnName("id_actividad_economica");
            entity.Property(e => e.IdCedulaResidencia)
                .HasMaxLength(45)
                .HasColumnName("id_cedula_residencia");
            entity.Property(e => e.IdEstadoCivil)
                .HasColumnType("int(11)")
                .HasColumnName("id_estado_civil");
            entity.Property(e => e.IdMunicipio)
                .HasComment("CAMBIAR A VARCHAR(8)")
                .HasColumnType("int(11)")
                .HasColumnName("id_municipio");
            entity.Property(e => e.IdPais)
                .HasDefaultValueSql("'158'")
                .HasComment("158 es nicaragua")
                .HasColumnType("int(11)")
                .HasColumnName("id_pais");
            entity.Property(e => e.IdRubroPrincipal)
                .HasColumnType("int(11)")
                .HasColumnName("id_rubro_principal");
            entity.Property(e => e.IdTipoDocumento)
                .HasDefaultValueSql("'1'")
                .HasComment("1 Cedula Nacional\n2 Ruc Juridica\n3 Cedula Residencia\n4 Pasaporte nacional residente extranjero\n5 Pasaporte extranjero ")
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_documento");
            entity.Property(e => e.IdTipoPersona)
                .HasDefaultValueSql("'1'")
                .HasComment("1 Natural Nacional\n2 Natural Extranjero\n3 Juridica Nacional\n4 Juridica Extranjera")
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_persona");
            entity.Property(e => e.IdTipoZona)
                .HasComment("1 Urbana\\n2 Rural")
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_zona");
            entity.Property(e => e.Imprevistos)
                .HasPrecision(10, 2)
                .HasColumnName("imprevistos");
            entity.Property(e => e.Ingresos)
                .HasPrecision(10, 2)
                .HasColumnName("ingresos");
            entity.Property(e => e.MontoGarantia)
                .HasPrecision(10, 2)
                .HasColumnName("monto_garantia");
            entity.Property(e => e.MontoRemesa)
                .HasPrecision(10, 2)
                .HasColumnName("monto_remesa");
            entity.Property(e => e.Municipio)
                .HasMaxLength(45)
                .HasColumnName("municipio");
            entity.Property(e => e.MunicipioNegocio)
                .HasMaxLength(45)
                .HasColumnName("municipio_negocio");
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(45)
                .HasDefaultValueSql("'NICARAGUENSE'")
                .HasColumnName("nacionalidad");
            entity.Property(e => e.Negocio)
                .HasMaxLength(45)
                .HasColumnName("negocio");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres");
            entity.Property(e => e.OtrosGastos)
                .HasPrecision(10, 2)
                .HasColumnName("otros_gastos");
            entity.Property(e => e.OtrosIngresos)
                .HasPrecision(10, 2)
                .HasColumnName("otros_ingresos");
            entity.Property(e => e.PaisEmisorCedula)
                .HasMaxLength(45)
                .HasColumnName("pais_emisor_cedula");
            entity.Property(e => e.Pep)
                .HasMaxLength(2)
                .HasDefaultValueSql("'NO'")
                .IsFixedLength()
                .HasColumnName("pep");
            entity.Property(e => e.PersonaEnviaRemesa)
                .HasMaxLength(45)
                .HasColumnName("persona_envia_remesa");
            entity.Property(e => e.Profesion)
                .HasMaxLength(45)
                .HasColumnName("profesion");
            entity.Property(e => e.Promotor)
                .HasMaxLength(50)
                .HasColumnName("promotor");
            entity.Property(e => e.RecibeRemesas).HasColumnName("recibe_remesas");
            entity.Property(e => e.Ref1Celular)
                .HasMaxLength(45)
                .HasColumnName("ref1_celular");
            entity.Property(e => e.Ref1Direccion)
                .HasMaxLength(45)
                .HasColumnName("ref1_direccion");
            entity.Property(e => e.Ref1Nombres)
                .HasMaxLength(45)
                .HasColumnName("ref1_nombres");
            entity.Property(e => e.Ref1Parentesco)
                .HasMaxLength(45)
                .HasColumnName("ref1_parentesco");
            entity.Property(e => e.Ref1TiempoConocerlo)
                .HasMaxLength(45)
                .HasColumnName("ref1_tiempo_conocerlo");
            entity.Property(e => e.Ref2Celular)
                .HasMaxLength(45)
                .HasColumnName("ref2_celular");
            entity.Property(e => e.Ref2Direccion)
                .HasMaxLength(45)
                .HasColumnName("ref2_direccion");
            entity.Property(e => e.Ref2Nombres)
                .HasMaxLength(45)
                .HasColumnName("ref2_nombres");
            entity.Property(e => e.Ref2Parentesco)
                .HasMaxLength(45)
                .HasColumnName("ref2_parentesco");
            entity.Property(e => e.Ref2TiempoConocerlo)
                .HasMaxLength(45)
                .HasColumnName("ref2_tiempo_conocerlo");
            entity.Property(e => e.Resultado)
                .HasPrecision(10, 2)
                .HasColumnName("resultado");
            entity.Property(e => e.RubroPrincipal)
                .HasMaxLength(100)
                .HasColumnName("rubro_principal");
            entity.Property(e => e.SaldoTotalCliente)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_total_cliente");
            entity.Property(e => e.ServiciosBasicos)
                .HasPrecision(10, 2)
                .HasColumnName("servicios_basicos");
            entity.Property(e => e.Sexo)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("sexo");
            entity.Property(e => e.Telefono)
                .HasMaxLength(9)
                .HasColumnName("telefono");
            entity.Property(e => e.Telefono2)
                .HasMaxLength(9)
                .HasColumnName("telefono2");
            entity.Property(e => e.TiempoNegocio)
                .HasMaxLength(45)
                .HasColumnName("tiempo_negocio");
            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(45)
                .HasComment("descripcion del tipo de documento")
                .HasColumnName("tipo_documento");
            entity.Property(e => e.TipoLocalNegocio)
                .HasMaxLength(45)
                .HasColumnName("tipo_local_negocio");
            entity.Property(e => e.TipoPersona)
                .HasMaxLength(45)
                .HasDefaultValueSql("'NATURAL'")
                .HasColumnName("tipo_persona");
            entity.Property(e => e.TotalDesembolsado)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("monto total desembolsado historico")
                .HasColumnName("total_desembolsado");
            entity.Property(e => e.Ventanilla)
                .HasMaxLength(100)
                .HasColumnName("ventanilla");
            entity.Property(e => e.Zona)
                .HasMaxLength(45)
                .HasColumnName("zona");
        });

        modelBuilder.Entity<CntBalanza>(entity =>
        {
            entity.HasKey(e => new { e.Mes, e.CtaContable, e.IdMoneda })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0 });

            entity.ToTable("cnt_balanza", tb => tb.HasComment("Para registrar la balanza mensual"));

            entity.Property(e => e.Mes)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("mes");
            entity.Property(e => e.CtaContable)
                .HasMaxLength(50)
                .HasColumnName("cta_contable");
            entity.Property(e => e.IdMoneda)
                .HasColumnType("int(11)")
                .HasColumnName("id_moneda");
            entity.Property(e => e.CreditosMes)
                .HasColumnType("double(10,2)")
                .HasColumnName("creditos_mes");
            entity.Property(e => e.DebitosMes)
                .HasColumnType("double(10,2)")
                .HasColumnName("debitos_mes");
            entity.Property(e => e.Saldo)
                .HasColumnType("double(10,2)")
                .HasColumnName("saldo");
            entity.Property(e => e.SaldoInicial)
                .HasColumnType("double(10,2)")
                .HasColumnName("saldo_inicial");
        });

        modelBuilder.Entity<CorteCartera>(entity =>
        {
            entity.HasKey(e => new { e.MesCorte, e.Iddesembolso })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("corte_cartera", tb => tb.HasComment("Registrar el corte de cartera por mes"));

            entity.HasIndex(e => e.Descripcion, "descripcion");

            entity.HasIndex(e => e.EstadoCorte, "estado");

            entity.Property(e => e.MesCorte)
                .HasMaxLength(20)
                .HasComment("01-2020, 02-2020...")
                .HasColumnName("mes_corte");
            entity.Property(e => e.Iddesembolso).HasColumnName("iddesembolso");
            entity.Property(e => e.CapMesSiguiente)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("cap_mes_siguiente");
            entity.Property(e => e.CapitalReclasificadoAVencido)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("capital_reclasificado_a_vencido");
            entity.Property(e => e.CateEstadisticas)
                .HasMaxLength(45)
                .HasDefaultValueSql("''")
                .HasColumnName("cate_estadisticas");
            entity.Property(e => e.Categoria)
                .HasMaxLength(45)
                .HasComment("al dia, 1 a15...")
                .HasColumnName("categoria");
            entity.Property(e => e.Clasificacion)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasComment("1 0 a15\n2 16  30\n3 31 60\n4 61 90\n5 > 90")
                .HasColumnName("clasificacion");
            entity.Property(e => e.Codcredito)
                .HasMaxLength(45)
                .HasColumnName("codcredito");
            entity.Property(e => e.CuotasCanceladas)
                .HasColumnType("int(11)")
                .HasColumnName("cuotas_canceladas");
            entity.Property(e => e.CuotasPendientes)
                .HasColumnType("int(11)")
                .HasColumnName("cuotas_pendientes");
            entity.Property(e => e.CuotasVencidas)
                .HasColumnType("int(11)")
                .HasColumnName("cuotas_vencidas");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasComment("marzo 2020, abril 2020")
                .HasColumnName("descripcion");
            entity.Property(e => e.Dias)
                .HasComment("dias de vencido")
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.DiasCorte)
                .HasPrecision(8, 4)
                .HasDefaultValueSql("'0.0000'")
                .HasColumnName("dias_corte");
            entity.Property(e => e.DiasMora)
                .HasDefaultValueSql("'0'")
                .HasComment("dias desde la cuota en mora")
                .HasColumnType("int(11)")
                .HasColumnName("dias_mora");
            entity.Property(e => e.DiasPorVencer)
                .HasColumnType("int(11)")
                .HasColumnName("dias_por_vencer");
            entity.Property(e => e.EstadoActual)
                .HasMaxLength(45)
                .HasColumnName("estado_actual");
            entity.Property(e => e.EstadoCartera)
                .HasMaxLength(45)
                .HasComment("CORRIENTE, INCOBRABLE, JUDICIAL")
                .HasColumnName("estado_cartera");
            entity.Property(e => e.EstadoCorte)
                .HasMaxLength(45)
                .HasComment("VIGENTE, CANCELADO, SANEADO")
                .HasColumnName("estado_corte");
            entity.Property(e => e.FechaDiasMora).HasColumnName("fecha_dias_mora");
            entity.Property(e => e.FechaVencimiento).HasColumnName("fecha_vencimiento");
            entity.Property(e => e.FormaRecuperacion)
                .HasMaxLength(45)
                .HasColumnName("forma_recuperacion");
            entity.Property(e => e.GasMesSiguiente)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("gas_mes_siguiente");
            entity.Property(e => e.Gestorcorte)
                .HasMaxLength(45)
                .HasColumnName("gestorcorte");
            entity.Property(e => e.IdEstadoCredito)
                .HasComment("6 Activo\\n7 Cancelado\n10 Saneado")
                .HasColumnType("int(11)")
                .HasColumnName("id_estado_credito");
            entity.Property(e => e.IdOficina)
                .HasComment("codigo de la sucursal")
                .HasColumnType("int(11)")
                .HasColumnName("id_oficina");
            entity.Property(e => e.IdSituacionCredito)
                .HasComment("1 Vigente\n2 Prorrogado\n3 Reestructurado\n4 Vencido\n5 Cobro Judicial\n6 Saneado")
                .HasColumnType("int(11)")
                .HasColumnName("id_situacion_credito");
            entity.Property(e => e.IntMesSiguiente)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("int_mes_siguiente");
            entity.Property(e => e.InteresCorriente)
                .HasPrecision(10, 2)
                .HasColumnName("interes_corriente");
            entity.Property(e => e.InteresVencidos)
                .HasPrecision(10, 2)
                .HasColumnName("interes_vencidos");
            entity.Property(e => e.ManMesSiguiente)
                .HasPrecision(10)
                .HasDefaultValueSql("'0'")
                .HasColumnName("man_mes_siguiente");
            entity.Property(e => e.MontoComisiones)
                .HasPrecision(10, 2)
                .HasComment("seguro, mant, capacitacion")
                .HasColumnName("monto_comisiones");
            entity.Property(e => e.MontoInt)
                .HasPrecision(10, 2)
                .HasColumnName("monto_int");
            entity.Property(e => e.MontoPp)
                .HasPrecision(10, 2)
                .HasColumnName("monto_pp");
            entity.Property(e => e.MontoProvision)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("monto_provision");
            entity.Property(e => e.MtoEnMora)
                .HasPrecision(10, 2)
                .HasColumnName("mto_en_mora");
            entity.Property(e => e.MtoSaneado)
                .HasPrecision(10, 2)
                .HasColumnName("mto_saneado");
            entity.Property(e => e.NivelRiesgo)
                .HasMaxLength(30)
                .HasColumnName("nivel_riesgo");
            entity.Property(e => e.NuevosDesembolsosCapital)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("nuevos_desembolsos_capital");
            entity.Property(e => e.PagosComisiones)
                .HasPrecision(10, 2)
                .HasColumnName("pagos_comisiones");
            entity.Property(e => e.PagosInt)
                .HasPrecision(10, 2)
                .HasColumnName("pagos_int");
            entity.Property(e => e.PagosPp)
                .HasPrecision(10, 2)
                .HasColumnName("pagos_pp");
            entity.Property(e => e.PagosRecibidosCapital)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("pagos_recibidos_capital");
            entity.Property(e => e.PasoAVencidoEnMes)
                .HasMaxLength(2)
                .HasDefaultValueSql("'NO'")
                .IsFixedLength()
                .HasColumnName("paso_a_vencido_en_mes");
            entity.Property(e => e.PlazoDias)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("plazo_dias");
            entity.Property(e => e.PpMesSiguiente)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("saldo pp pendiente a recuperar en el mes siguiente")
                .HasColumnName("pp_mes_siguiente");
            entity.Property(e => e.SaldoActualVencido)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_actual_vencido");
            entity.Property(e => e.SaldoActualVigente)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_actual_vigente");
            entity.Property(e => e.SaldoAnt)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_ant");
            entity.Property(e => e.SaldoAntVencido)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_ant_vencido");
            entity.Property(e => e.SaldoAntVigente)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_ant_vigente");
            entity.Property(e => e.SaldoInt)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_int");
            entity.Property(e => e.SaldoPp)
                .HasPrecision(10, 2)
                .HasComment("Monto principal")
                .HasColumnName("saldo_pp");
            entity.Property(e => e.SaldoTotalCorte)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("saldo total de vencidos con mas de 4 cuotas")
                .HasColumnName("saldo_total_corte");
            entity.Property(e => e.Saneado)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasComment("si, no, - para indefinidos y que se calulcan despues")
                .HasColumnName("saneado");
            entity.Property(e => e.SegMesSiguiente)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("saldo de comisiones del mes siguiente (seguro, capacitacion, etc)")
                .HasColumnName("seg_mes_siguiente");
            entity.Property(e => e.TasaDiaria)
                .HasPrecision(8, 4)
                .HasDefaultValueSql("'0.0000'")
                .HasColumnName("tasa_diaria");
            entity.Property(e => e.TasaPeriodo)
                .HasPrecision(8, 4)
                .HasDefaultValueSql("'0.0000'")
                .HasColumnName("tasa_periodo");
            entity.Property(e => e.Tc)
                .HasPrecision(6, 4)
                .HasColumnName("tc");
            entity.Property(e => e.UltFechaPago).HasColumnName("ult_fecha_pago");
        });

        modelBuilder.Entity<CriteriosEvaluacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("criterios_evaluacion");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<CuotaMe>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("cuota_mes");

            entity.Property(e => e.DesembolsoId)
                .HasColumnName("desembolso_id")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.EstadoCartera)
                .HasDefaultValueSql("'CORRIENTE'")
                .HasComment("corresponde a la situacion del credito\\\\ncorriente, vencida, saneada, reestructurada, prorrogado")
                .HasColumnType("enum('CORRIENTE','VENCIDO','JUDICIAL','INCOBRABLE','REESTRUCTURADO','ASUNCION DE ADEUDO','SANEADO')")
                .HasColumnName("estado_cartera")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.FechaUltPago)
                .HasComment("fecha que realizo el ultimo pago para calculo de mora")
                .HasColumnName("fecha_ult_pago");
            entity.Property(e => e.FormaRecuperacion)
                .HasMaxLength(45)
                .HasDefaultValueSql("'RECUPERACION NORMAL'")
                .HasColumnName("forma_recuperacion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Mes)
                .HasMaxLength(7)
                .HasDefaultValueSql("''")
                .HasColumnName("mes")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Numcuota)
                .HasColumnType("int(11)")
                .HasColumnName("numcuota");
            entity.Property(e => e.Saldo)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo");
            entity.Property(e => e.SaldoCapacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_capacitacion");
            entity.Property(e => e.SaldoGastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_gastosadmin");
            entity.Property(e => e.SaldoIntereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_intereses");
            entity.Property(e => e.SaldoMant)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_mant");
            entity.Property(e => e.SaldoSeguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_seguro");
        });

        modelBuilder.Entity<CuotaTmp>(entity =>
        {
            entity.HasKey(e => e.Numcuota).HasName("PRIMARY");

            entity
                .ToTable("cuota_tmp")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.Numcuota)
                .HasColumnType("int(11)")
                .HasColumnName("numcuota");
            entity.Property(e => e.Cancelada)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("cancelada");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.DesembolsoId).HasColumnName("desembolso_id");
            entity.Property(e => e.Dias)
                .HasDefaultValueSql("'0'")
                .HasComment("Almacena los dias de atraso que tuvo la cuota al momento de ser cancelada")
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.FechaUltPago)
                .HasComment("fecha que realizo el ultimo pago para calculo de mora")
                .HasColumnName("fecha_ult_pago");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Interes)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("interes");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.No)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("no");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("pp");
            entity.Property(e => e.Saldo)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo");
            entity.Property(e => e.SaldoCapacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_capacitacion");
            entity.Property(e => e.SaldoGastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_gastosadmin");
            entity.Property(e => e.SaldoIntereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_intereses");
            entity.Property(e => e.SaldoMant)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_mant");
            entity.Property(e => e.SaldoMora)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_mora");
            entity.Property(e => e.SaldoSeguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_seguro");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
        });

        modelBuilder.Entity<CuotaTmp2>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("cuota_tmp2");

            entity.Property(e => e.Cancelada)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("cancelada")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.DesembolsoId)
                .HasColumnName("desembolso_id")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Dias)
                .HasDefaultValueSql("'0'")
                .HasComment("Almacena los dias de atraso que tuvo la cuota al momento de ser cancelada")
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.FechaUltPago)
                .HasComment("fecha que realizo el ultimo pago para calculo de mora")
                .HasColumnName("fecha_ult_pago");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Interes)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("interes");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.No)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("no");
            entity.Property(e => e.Numcuota)
                .HasColumnType("int(11)")
                .HasColumnName("numcuota");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("pp");
            entity.Property(e => e.Saldo)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo");
            entity.Property(e => e.SaldoCapacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_capacitacion");
            entity.Property(e => e.SaldoGastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_gastosadmin");
            entity.Property(e => e.SaldoIntereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_intereses");
            entity.Property(e => e.SaldoMant)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_mant");
            entity.Property(e => e.SaldoMora)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_mora");
            entity.Property(e => e.SaldoSeguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_seguro");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
        });

        modelBuilder.Entity<Cuotum>(entity =>
        {
            entity.HasKey(e => e.Numcuota).HasName("PRIMARY");

            entity
                .ToTable("cuota")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.FechaPago, "fecha_pago");

            entity.HasIndex(e => e.Cancelada, "fxcancelada");

            entity.HasIndex(e => e.DesembolsoId, "iddesemb");

            entity.Property(e => e.Numcuota)
                .HasColumnType("int(11)")
                .HasColumnName("numcuota");
            entity.Property(e => e.Cancelada)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("cancelada");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.DesembolsoId).HasColumnName("desembolso_id");
            entity.Property(e => e.Dias)
                .HasDefaultValueSql("'0'")
                .HasComment("Almacena los dias de atraso que tuvo la cuota al momento de ser cancelada")
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.FechaUltPago)
                .HasComment("fecha que realizo el ultimo pago para calculo de mora")
                .HasColumnName("fecha_ult_pago");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Interes)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("interes");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.No)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("no");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("pp");
            entity.Property(e => e.Saldo)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo");
            entity.Property(e => e.SaldoCapacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_capacitacion");
            entity.Property(e => e.SaldoGastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_gastosadmin");
            entity.Property(e => e.SaldoInteres)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_interes");
            entity.Property(e => e.SaldoIntereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_intereses");
            entity.Property(e => e.SaldoMant)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_mant");
            entity.Property(e => e.SaldoMora)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_mora");
            entity.Property(e => e.SaldoSeguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_seguro");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
        });

        modelBuilder.Entity<Desembolso>(entity =>
        {
            entity.HasKey(e => new { e.Sucursal, e.Codigo })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity
                .ToTable("desembolso")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Estado, "estado");

            entity.HasIndex(e => e.Fecha, "fech");

            entity.HasIndex(e => e.Anulado, "fkanul");

            entity.HasIndex(e => e.ClienteCod, "fkcliente");

            entity.HasIndex(e => e.Iddesembolso, "fkiddesembolso");

            entity.HasIndex(e => new { e.Sucursal, e.Anulado, e.Fecha }, "idx_reporte_anulados");

            entity.HasIndex(e => new { e.Sucursal, e.Estado, e.UltFechaPago }, "idx_reporte_cancelados");

            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal");
            entity.Property(e => e.Codigo)
                .HasMaxLength(45)
                .HasComment("codigo del desembolso combinado con la sucursal")
                .HasColumnName("codigo");
            entity.Property(e => e.ActSaldo)
                .HasDefaultValueSql("'0'")
                .HasComment("para actualizar el saldo del desembolso")
                .HasColumnName("act_saldo");
            entity.Property(e => e.Agrupacion)
                .HasMaxLength(45)
                .HasColumnName("agrupacion");
            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado");
            entity.Property(e => e.CancelaEnMes)
                .HasComment("1 Cancela en el mismo mes que vencia\n0 Cancela en un mes diferente al vencimiento, unido con los dias se puede determinar si es anticipado (negativos) o vencidos(positivos)")
                .HasColumnName("cancela_en_mes");
            entity.Property(e => e.CantPagos)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("cant_pagos");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.Clasificacion)
                .HasMaxLength(2)
                .HasComment("Clasificacion del caredito de acuerdo al promedio de dias de atraso")
                .HasColumnName("clasificacion");
            entity.Property(e => e.ClienteCod)
                .HasColumnType("int(11)")
                .HasColumnName("cliente_cod");
            entity.Property(e => e.Condicion)
                .HasMaxLength(45)
                .HasDefaultValueSql("'NV'")
                .HasComment("0=Nuevo\\\\\\\\\\\\\\\\n1=Represtamo (otro desembolso seguido del anterior)\\\\\\\\\\\\\\\\n2=Reactivacion (despues de 6 meses sin desembolsarle)")
                .HasColumnName("condicion");
            entity.Property(e => e.Desembolsador)
                .HasMaxLength(45)
                .HasColumnName("desembolsador");
            entity.Property(e => e.Dias)
                .HasDefaultValueSql("'0'")
                .HasComment("dais de atraso o adelanto que tuvo el credito al momento de cancelarlo")
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'PENDIENTE'")
                .HasComment("pendiente(VIGENTE)\\ncancelado")
                .HasColumnType("enum('PENDIENTE','CANCELADO')")
                .HasColumnName("estado");
            entity.Property(e => e.EstadoCartera)
                .HasDefaultValueSql("'CORRIENTE'")
                .HasComment("corresponde a la situacion del credito\\\\ncorriente, vencida, saneada, reestructurada, prorrogado")
                .HasColumnType("enum('CORRIENTE','VENCIDO','JUDICIAL','INCOBRABLE','REESTRUCTURADO','ASUNCION DE ADEUDO','SANEADO')")
                .HasColumnName("estado_cartera");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.FechaAnula)
                .HasColumnType("datetime")
                .HasColumnName("fecha_anula");
            entity.Property(e => e.FechaCambioFormaRecuperacion)
                .HasColumnType("datetime")
                .HasColumnName("fecha_cambio_forma_recuperacion");
            entity.Property(e => e.FechaEstado)
                .HasComment("Fecha en que cambia el estado de la cartera, corriente, incobrable, cobro judicial")
                .HasColumnName("fecha_estado");
            entity.Property(e => e.FechaIngreso)
                .HasColumnType("datetime")
                .HasColumnName("fecha_ingreso");
            entity.Property(e => e.FechaModificacion)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("fecha_modificacion");
            entity.Property(e => e.FechaPrimerPago).HasColumnName("fecha_primer_pago");
            entity.Property(e => e.FechaUltDesembolso)
                .HasComment("Registro de la fecha del desembolso anterior")
                .HasColumnName("fecha_ult_desembolso");
            entity.Property(e => e.FechaVence).HasColumnName("fecha_vence");
            entity.Property(e => e.FechafinSeguroDes)
                .HasComment("la fecha de cobertura que queda establecida en el cliente con este desembolos, sirve para cuando se restaura un desembolso anulado")
                .HasColumnName("fechafin_seguro_des");
            entity.Property(e => e.FechafinSeguroResp).HasColumnName("fechafin_seguro_resp");
            entity.Property(e => e.FechainiSeguroDes).HasColumnName("fechaini_seguro_des");
            entity.Property(e => e.FechainiSeguroResp)
                .HasComment("respaldo de la fecha de seguro antes del desembolso")
                .HasColumnName("fechaini_seguro_resp");
            entity.Property(e => e.FormaRecuperacion)
                .HasMaxLength(45)
                .HasDefaultValueSql("'RECUPERACION NORMAL'")
                .HasColumnName("forma_recuperacion");
            entity.Property(e => e.Garantia)
                .HasPrecision(10, 2)
                .HasColumnName("garantia");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Gestor)
                .HasMaxLength(45)
                .HasColumnName("gestor");
            entity.Property(e => e.IdAgrupacion)
                .HasColumnType("int(11)")
                .HasColumnName("id_agrupacion");
            entity.Property(e => e.IdAnalista)
                .HasMaxLength(16)
                .HasComment("cedula del analista (promotor) debe coincidir con el campo promotor")
                .HasColumnName("id_analista");
            entity.Property(e => e.IdFormaEntrega)
                .HasDefaultValueSql("'1'")
                .HasComment("1 Efectivo\n2 cheque\n3 deposito\n4 transferencia")
                .HasColumnType("int(11)")
                .HasColumnName("id_forma_entrega");
            entity.Property(e => e.IdModalidadCredito)
                .HasDefaultValueSql("'3'")
                .HasColumnType("int(11)")
                .HasColumnName("id_modalidad_credito");
            entity.Property(e => e.IdMoneda)
                .HasDefaultValueSql("'1'")
                .HasComment("1 Nacional Mto valor\n2 Nacional sin Mto\n3 Extranjera")
                .HasColumnType("int(11)")
                .HasColumnName("id_moneda");
            entity.Property(e => e.IdSectorEconomico)
                .HasDefaultValueSql("'4'")
                .HasColumnType("int(11)")
                .HasColumnName("id_sector_economico");
            entity.Property(e => e.IdTipoCredito)
                .HasDefaultValueSql("'1'")
                .HasComment("1 Empresarial\\\\n2 Personal")
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_credito");
            entity.Property(e => e.IdTipoFondo)
                .HasDefaultValueSql("'1'")
                .HasComment("1 fondos propios\n2 papel comercial\n3 bono\n4 deuda subordinada\n5 financiamiento de instituciones financieras\n6 donaciones")
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_fondo");
            entity.Property(e => e.IdTipoLugar)
                .HasDefaultValueSql("'1'")
                .HasComment("1 sucursal\n2 recolector/desembolsador\n3 deposito a cta\n4 cheque\n5 transferencia\n6 agente")
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_lugar");
            entity.Property(e => e.Iddesembolso).HasColumnName("iddesembolso");
            entity.Property(e => e.IntMora)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("int_mora");
            entity.Property(e => e.InteresTotal)
                .HasPrecision(8, 6)
                .HasDefaultValueSql("'0.000000'")
                .HasColumnName("interes_total");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Modalidad)
                .HasMaxLength(150)
                .HasDefaultValueSql("'PRESTAMO PERSONAL'")
                .HasColumnName("modalidad");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("monto");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasComment("Guarda la mora que hay que cobrar por el saldo del desembolso")
                .HasColumnName("mora_pend");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
            entity.Property(e => e.OrigenFondo)
                .HasMaxLength(45)
                .HasColumnName("origen_fondo");
            entity.Property(e => e.Periodo)
                .HasDefaultValueSql("'1'")
                .HasComment("periodo del desembolso (DIARIO, SEMANAL, QUINCENAL, MENSUAL)")
                .HasColumnType("int(11)")
                .HasColumnName("periodo");
            entity.Property(e => e.Plazo)
                .HasDefaultValueSql("'0'")
                .HasComment("cantidad de cuotas")
                .HasColumnType("int(11)")
                .HasColumnName("plazo");
            entity.Property(e => e.PlazoMeses)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Plazo en meses")
                .HasColumnName("plazo_meses");
            entity.Property(e => e.Programa)
                .HasMaxLength(45)
                .HasDefaultValueSql("'NORMAL'")
                .HasColumnName("programa");
            entity.Property(e => e.Promotor)
                .HasMaxLength(45)
                .HasColumnName("promotor");
            entity.Property(e => e.RazonAnulado)
                .HasMaxLength(90)
                .HasColumnName("razon_anulado");
            entity.Property(e => e.SaldoTotal)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_total");
            entity.Property(e => e.Saneado)
                .HasDefaultValueSql("'0'")
                .HasColumnName("saneado");
            entity.Property(e => e.SectorEconomico)
                .HasMaxLength(150)
                .HasDefaultValueSql("'COMERCIO'")
                .HasColumnName("sector_economico");
            entity.Property(e => e.SegFechaInicial)
                .HasComment("Fecha para los creditos quincenales")
                .HasColumnName("seg_fecha_inicial");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
            entity.Property(e => e.SituacionCancela)
                .HasMaxLength(45)
                .HasComment("Situacion del credito al cancelarlo")
                .HasColumnName("situacion_cancela");
            entity.Property(e => e.Tasa)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tasa");
            entity.Property(e => e.TasaCapacitacion)
                .HasPrecision(4, 2)
                .HasColumnName("tasa_capacitacion");
            entity.Property(e => e.TasaGastosadmin)
                .HasPrecision(4, 2)
                .HasColumnName("tasa_gastosadmin");
            entity.Property(e => e.TasaMant)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tasa_mant");
            entity.Property(e => e.TasaSeguro)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tasa_seguro");
            entity.Property(e => e.Tc)
                .HasPrecision(6, 4)
                .HasColumnName("tc");
            entity.Property(e => e.TipoCondicion)
                .HasMaxLength(45)
                .HasComment("ANTICIPADO\\nCORRIENTE\\nANTERIOR\\nSe refiere a la condicion del nuevo credito con respecto a la cancelacion del credito anterior")
                .HasColumnName("tipo_condicion");
            entity.Property(e => e.UltFechaPago)
                .HasComment("Fecha que se realizo el ultimo pago, para calcular dias en mora")
                .HasColumnName("ult_fecha_pago");
        });

        modelBuilder.Entity<DesembolsoTmp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("desembolso_tmp");

            entity.Property(e => e.ActSaldo)
                .HasDefaultValueSql("'0'")
                .HasComment("para actualizar el saldo del desembolso")
                .HasColumnName("act_saldo");
            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.CancelaEnMes)
                .HasComment("1 Cancela en el mismo mes que vencia\n0 Cancela en un mes diferente al vencimiento, unido con los dias se puede determinar si es anticipado (negativos) o vencidos(positivos)")
                .HasColumnName("cancela_en_mes");
            entity.Property(e => e.CantPagos)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("cant_pagos");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.Clasificacion)
                .HasMaxLength(2)
                .HasComment("Clasificacion del caredito de acuerdo al promedio de dias de atraso")
                .HasColumnName("clasificacion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.ClienteCod)
                .HasColumnType("int(11)")
                .HasColumnName("cliente_cod");
            entity.Property(e => e.Codigo)
                .HasMaxLength(45)
                .HasComment("codigo del desembolso combinado con la sucursal")
                .HasColumnName("codigo")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Condicion)
                .HasMaxLength(45)
                .HasDefaultValueSql("'NV'")
                .HasComment("0=Nuevo\\\\\\\\\\\\\\\\n1=Represtamo (otro desembolso seguido del anterior)\\\\\\\\\\\\\\\\n2=Reactivacion (despues de 6 meses sin desembolsarle)")
                .HasColumnName("condicion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Desembolsador)
                .HasMaxLength(45)
                .HasColumnName("desembolsador")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Dias)
                .HasDefaultValueSql("'0'")
                .HasComment("dais de atraso o adelanto que tuvo el credito al momento de cancelarlo")
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'PENDIENTE'")
                .HasComment("pendiente(VIGENTE)\\ncancelado")
                .HasColumnType("enum('PENDIENTE','CANCELADO')")
                .HasColumnName("estado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.EstadoCartera)
                .HasDefaultValueSql("'CORRIENTE'")
                .HasComment("corresponde a la situacion del credito\ncorriente, vencida, saneada, reestructurada, prorrogado")
                .HasColumnType("enum('CORRIENTE','VENCIDO','JUDICIAL','INCOBRABLE')")
                .HasColumnName("estado_cartera")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.FechaAnula)
                .HasColumnType("datetime")
                .HasColumnName("fecha_anula");
            entity.Property(e => e.FechaEstado)
                .HasComment("Fecha en que cambia el estado de la cartera, corriente, incobrable, cobro judicial")
                .HasColumnName("fecha_estado");
            entity.Property(e => e.FechaIngreso)
                .HasColumnType("datetime")
                .HasColumnName("fecha_ingreso");
            entity.Property(e => e.FechaModificacion)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("fecha_modificacion");
            entity.Property(e => e.FechaPrimerPago).HasColumnName("fecha_primer_pago");
            entity.Property(e => e.FechaUltDesembolso)
                .HasComment("Registro de la fecha del desembolso anterior")
                .HasColumnName("fecha_ult_desembolso");
            entity.Property(e => e.FechaVence).HasColumnName("fecha_vence");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Gestor)
                .HasMaxLength(45)
                .HasColumnName("gestor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.IdAnalista)
                .HasMaxLength(16)
                .HasComment("cedula del analista")
                .HasColumnName("id_analista")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.IdModalidadCredito)
                .HasDefaultValueSql("'3'")
                .HasColumnType("int(11)")
                .HasColumnName("id_modalidad_credito");
            entity.Property(e => e.IdMoneda)
                .HasDefaultValueSql("'1'")
                .HasComment("1 Nacional Mto valor\n2 Nacional sin Mto\n3 Extranjera")
                .HasColumnType("int(11)")
                .HasColumnName("id_moneda");
            entity.Property(e => e.IdSectorEconomico)
                .HasDefaultValueSql("'4'")
                .HasColumnType("int(11)")
                .HasColumnName("id_sector_economico");
            entity.Property(e => e.IdTipoCredito)
                .HasDefaultValueSql("'1'")
                .HasComment("1 Empresarial\\\\n2 Personal")
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_credito");
            entity.Property(e => e.Iddesembolso)
                .HasColumnName("iddesembolso")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.IntMora)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("int_mora");
            entity.Property(e => e.InteresTotal)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("interes_total");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Modalidad)
                .HasMaxLength(150)
                .HasDefaultValueSql("'PRESTAMO PERSONAL'")
                .HasColumnName("modalidad")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("monto");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasComment("Guarda la mora que hay que cobrar por el saldo del desembolso")
                .HasColumnName("mora_pend");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
            entity.Property(e => e.Plazo)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("plazo");
            entity.Property(e => e.Promotor)
                .HasMaxLength(45)
                .HasColumnName("promotor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.SaldoTotal)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_total");
            entity.Property(e => e.Saneado)
                .HasDefaultValueSql("'0'")
                .HasColumnName("saneado");
            entity.Property(e => e.SectorEconomico)
                .HasMaxLength(150)
                .HasDefaultValueSql("'COMERCIO'")
                .HasColumnName("sector_economico")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
            entity.Property(e => e.SituacionCancela)
                .HasMaxLength(45)
                .HasComment("Situacion del credito al cancelarlo")
                .HasColumnName("situacion_cancela")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Tasa)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tasa");
            entity.Property(e => e.TasaCapacitacion)
                .HasPrecision(4, 2)
                .HasColumnName("tasa_capacitacion");
            entity.Property(e => e.TasaGastosadmin)
                .HasPrecision(4, 2)
                .HasColumnName("tasa_gastosadmin");
            entity.Property(e => e.TasaMant)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tasa_mant");
            entity.Property(e => e.TasaSeguro)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tasa_seguro");
            entity.Property(e => e.Tc)
                .HasPrecision(6, 4)
                .HasColumnName("tc");
            entity.Property(e => e.TipoCondicion)
                .HasMaxLength(45)
                .HasComment("ANTICIPADO\\nCORRIENTE\\nANTERIOR\\nSe refiere a la condicion del nuevo credito con respecto a la cancelacion del credito anterior")
                .HasColumnName("tipo_condicion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.UltFechaPago)
                .HasComment("Fecha que se realizo el ultimo pago, para calcular dias en mora")
                .HasColumnName("ult_fecha_pago");
        });

        modelBuilder.Entity<DestinoCredito>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("destino_credito");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
            entity.Property(e => e.IdPrograma)
                .HasDefaultValueSql("'0'")
                .HasComment("Programa al que puede estar asociado")
                .HasColumnType("int(11)")
                .HasColumnName("id_programa");
        });

        modelBuilder.Entity<DiaTrabajo>(entity =>
        {
            entity.HasKey(e => e.Idsucursal).HasName("PRIMARY");

            entity.ToTable("dia_trabajo", tb => tb.HasComment("Control del dia de trabajo activo para cada sucursal"));

            entity.HasIndex(e => e.Estado, "fkEstado");

            entity.Property(e => e.Idsucursal)
                .ValueGeneratedNever()
                .HasComment("Guardará la fecha actual de trabajo por cada sucursal, cuando se cierre la fecha, se marca el estado a cerrado, y cuando se cree la nueva fecha de trabajo (apertura) se elimina la fecha anterior y se deja la nueva")
                .HasColumnType("int(11)")
                .HasColumnName("idsucursal");
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'ABIERTO'")
                .HasColumnType("enum('ABIERTO','CERRADO')")
                .HasColumnName("estado");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("empresa", tb => tb.HasComment("datos generales de la empresa"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Departamento)
                .HasMaxLength(45)
                .HasColumnName("departamento");
            entity.Property(e => e.Direccion)
                .HasMaxLength(120)
                .HasColumnName("direccion");
            entity.Property(e => e.Logo)
                .HasColumnType("blob")
                .HasColumnName("logo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(45)
                .HasColumnName("nombre");
            entity.Property(e => e.Ruc)
                .HasMaxLength(45)
                .HasColumnName("ruc");
            entity.Property(e => e.Tel1)
                .HasMaxLength(45)
                .HasColumnName("tel1");
            entity.Property(e => e.Tel2)
                .HasMaxLength(45)
                .HasColumnName("tel2");
        });

        modelBuilder.Entity<Entrada>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("entradas", tb => tb.HasComment("Controla entradas de dinero a cada centro de acopio\n"))
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Anulada).HasColumnName("anulada");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .HasColumnName("descripcion");
            entity.Property(e => e.DocRef)
                .HasMaxLength(45)
                .HasColumnName("doc_ref");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Monto)
                .HasPrecision(14, 2)
                .HasColumnName("monto");
            entity.Property(e => e.Origen)
                .HasMaxLength(45)
                .HasColumnName("origen");
            entity.Property(e => e.UsuarioRegistra)
                .HasMaxLength(45)
                .HasColumnName("usuario_registra");
        });

        modelBuilder.Entity<EstadoCivil>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("estado_civil");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<Feriado>(entity =>
        {
            entity.HasKey(e => e.Fecha).HasName("PRIMARY");

            entity.ToTable("feriados", tb => tb.HasComment("Control de dias que el sistema no tomará en cuenta para plan de pago"));

            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<Fiador>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("fiador", tb => tb.HasComment("Control de fiadores por credito\n"));

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula");
            entity.Property(e => e.Celular)
                .HasMaxLength(9)
                .HasColumnName("celular");
            entity.Property(e => e.Direccion)
                .HasMaxLength(45)
                .HasColumnName("direccion");
            entity.Property(e => e.EstadoCivil)
                .HasMaxLength(45)
                .HasColumnName("estado_civil");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(45)
                .HasColumnName("nombrecompleto");
            entity.Property(e => e.Profesion)
                .HasMaxLength(45)
                .HasColumnName("profesion");
            entity.Property(e => e.SolicitudId).HasColumnName("solicitud_id");
        });

        modelBuilder.Entity<FormaRecuperacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("forma_recuperacion", tb => tb.HasComment("Listado de la forma de recuperacion del credito"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasComment("SEGUN SIN RIESGO")
                .HasColumnName("descripcion");
            entity.Property(e => e.Sigla)
                .HasMaxLength(2)
                .HasColumnName("sigla");
        });

        modelBuilder.Entity<Garantium>(entity =>
        {
            entity.HasKey(e => new { e.Idgarantia, e.SolicitudId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("garantia", tb => tb.HasComment("Lista de garantias por desembolso"));

            entity.HasIndex(e => e.SolicitudId, "fkdesembolsoGarantia_idx");

            entity.Property(e => e.Idgarantia)
                .HasColumnType("int(11)")
                .HasColumnName("idgarantia");
            entity.Property(e => e.SolicitudId).HasColumnName("solicitud_id");
            entity.Property(e => e.Articulo)
                .HasMaxLength(45)
                .HasColumnName("articulo");
            entity.Property(e => e.Color)
                .HasMaxLength(45)
                .HasColumnName("color");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
            entity.Property(e => e.EstadoArticulo)
                .HasMaxLength(45)
                .HasColumnName("estado_articulo");
            entity.Property(e => e.Modelo)
                .HasMaxLength(45)
                .HasColumnName("modelo");
            entity.Property(e => e.Serie)
                .HasMaxLength(45)
                .HasColumnName("serie");
            entity.Property(e => e.Valor)
                .HasPrecision(10, 2)
                .HasColumnName("valor");

            entity.HasOne(d => d.Solicitud).WithMany(p => p.Garantia)
                .HasForeignKey(d => d.SolicitudId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_solicitud_id_garantia");
        });

        modelBuilder.Entity<MesPagado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mes_pagado", tb => tb.HasComment("Control de mensualidad por empresa"));

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.Mes)
                .HasMaxLength(45)
                .HasColumnName("mes");
            entity.Property(e => e.MontoDol)
                .HasPrecision(10, 2)
                .HasColumnName("monto_dol");
            entity.Property(e => e.Observacion)
                .HasMaxLength(45)
                .HasColumnName("observacion");
        });

        modelBuilder.Entity<ModalidadCredito>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("modalidad_credito", tb => tb.HasComment("Tabla para el control de la modalidad del credito"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(150)
                .HasComment("id_modalidad_credito")
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<Municipio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("municipio", tb => tb.HasComment("Lista de municipios	"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Departamento)
                .HasMaxLength(45)
                .HasColumnName("departamento");
            entity.Property(e => e.IdDepSinriesgo)
                .HasColumnType("int(11)")
                .HasColumnName("id_dep_sinriesgo");
            entity.Property(e => e.IdSinriesgo)
                .HasColumnType("int(11)")
                .HasColumnName("id_sinriesgo");
            entity.Property(e => e.Municipio1)
                .HasMaxLength(45)
                .HasColumnName("municipio");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.Codpago).HasName("PRIMARY");

            entity
                .ToTable("pago")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Fecha, "fecha");

            entity.HasIndex(e => e.CuotaNo, "fkCuotaPago_idx");

            entity.HasIndex(e => e.AbonoId, "fkDesembAbono_idx");

            entity.HasIndex(e => e.Codpago, "idx_codpago");

            entity.Property(e => e.Codpago)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("codpago");
            entity.Property(e => e.AbonoId).HasColumnName("abono_id");
            entity.Property(e => e.Accion)
                .HasDefaultValueSql("'N'")
                .HasComment("A  anular\nR restaurar\nN nada\nPara usar en los triggers")
                .HasColumnType("enum('A','R','N')")
                .HasColumnName("accion");
            entity.Property(e => e.ActSaldo)
                .HasDefaultValueSql("'0'")
                .HasComment("0 no actualizar en el trigger el saldo de la cuota\n1 actualizar en el trigger el saldo de la cuota")
                .HasColumnName("act_saldo");
            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.CuotaNo)
                .HasColumnType("int(11)")
                .HasColumnName("cuota_no");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Idpago).HasColumnName("idpago");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Mora)
                .HasPrecision(10, 2)
                .HasColumnName("mora");
            entity.Property(e => e.MoraActual)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("La mora que se calculo antes de realizar el pago y que sirve para revertir el mismo")
                .HasColumnName("mora_actual");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Guarda la mora que habia pendiente o saldo antes de aplicar el pago")
                .HasColumnName("mora_pend");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasColumnName("pp");
            entity.Property(e => e.Recaudador)
                .HasMaxLength(45)
                .HasDefaultValueSql("'admin'")
                .HasComment("Persona que realizo el cobro")
                .HasColumnName("recaudador");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");

            entity.HasOne(d => d.CuotaNoNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.CuotaNo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkCuotaPago");
        });

        modelBuilder.Entity<PagoHist>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pago_hist");

            entity.Property(e => e.AbonoId)
                .HasColumnName("abono_id")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Accion)
                .HasDefaultValueSql("'N'")
                .HasComment("A  anular\nR restaurar\nN nada\nPara usar en los triggers")
                .HasColumnType("enum('A','R','N')")
                .HasColumnName("accion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.ActSaldo)
                .HasDefaultValueSql("'0'")
                .HasComment("0 no actualizar en el trigger el saldo de la cuota\n1 actualizar en el trigger el saldo de la cuota")
                .HasColumnName("act_saldo");
            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.Codpago)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("codpago");
            entity.Property(e => e.CuotaNo)
                .HasColumnType("int(11)")
                .HasColumnName("cuota_no");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Idpago)
                .HasColumnName("idpago")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Mora)
                .HasPrecision(10, 2)
                .HasColumnName("mora");
            entity.Property(e => e.MoraActual)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("La mora que se calculo antes de realizar el pago y que sirve para revertir el mismo")
                .HasColumnName("mora_actual");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Guarda la mora que habia pendiente o saldo antes de aplicar el pago")
                .HasColumnName("mora_pend");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasColumnName("pp");
            entity.Property(e => e.Recaudador)
                .HasMaxLength(45)
                .HasDefaultValueSql("'admin'")
                .HasComment("Persona que realizo el cobro")
                .HasColumnName("recaudador")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
        });

        modelBuilder.Entity<Paise>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("paises");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(45)
                .HasColumnName("nacionalidad");
            entity.Property(e => e.Pais)
                .HasMaxLength(45)
                .HasColumnName("pais");
        });

        modelBuilder.Entity<Periodo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("periodos", tb => tb.HasComment("Tabla de periodos de cobro"));

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("'1'")
                .HasColumnName("activo");
            entity.Property(e => e.Base)
                .HasPrecision(6, 2)
                .HasColumnName("base");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
            entity.Property(e => e.Factor)
                .HasColumnType("int(11)")
                .HasColumnName("factor");
            entity.Property(e => e.IdSinriesgo)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("id_sinriesgo");
            entity.Property(e => e.Periodo1)
                .HasColumnType("int(11)")
                .HasColumnName("periodo");
            entity.Property(e => e.Plural)
                .HasMaxLength(45)
                .HasColumnName("plural");
            entity.Property(e => e.SiglaSinriesgo)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("sigla_sinriesgo");
        });

        modelBuilder.Entity<PlanPago>(entity =>
        {
            entity.HasKey(e => new { e.SolicitudId, e.Codpago })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("plan_pago");

            entity.Property(e => e.SolicitudId).HasColumnName("solicitud_id");
            entity.Property(e => e.Codpago)
                .HasColumnType("int(11)")
                .HasColumnName("codpago");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Interes)
                .HasPrecision(10, 2)
                .HasColumnName("interes");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasColumnName("pp");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasColumnName("seguro");
            entity.Property(e => e.Total)
                .HasPrecision(10, 2)
                .HasColumnName("total");

            entity.HasOne(d => d.Solicitud).WithMany(p => p.PlanPagos)
                .HasForeignKey(d => d.SolicitudId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_solicitud_id");
        });

        modelBuilder.Entity<Programa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("programa", tb => tb.HasComment("Controla los programas que pueden aplicar los clientes en sus creditos"));

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
            entity.Property(e => e.Programa1)
                .HasMaxLength(45)
                .HasColumnName("programa");
        });

        modelBuilder.Entity<Provisione>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("provisiones", tb => tb.HasComment("Tabla para el calculo de provisiones contables"));

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Clasificacion)
                .HasMaxLength(45)
                .HasColumnName("clasificacion");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasComment("AL DIA\n1 A15\n16 A 30")
                .HasColumnName("descripcion");
            entity.Property(e => e.DiasMax)
                .HasPrecision(10, 2)
                .HasComment("determina los dias maximos que entran en el rango")
                .HasColumnName("dias_max");
            entity.Property(e => e.DiasMin)
                .HasPrecision(5, 2)
                .HasComment("Determina los dias minimos que entran en el rango")
                .HasColumnName("dias_min");
            entity.Property(e => e.Provision)
                .HasPrecision(5, 2)
                .HasComment("% de provisión que se aplicará")
                .HasColumnName("provision");
            entity.Property(e => e.TipoRiesgo)
                .HasMaxLength(45)
                .HasColumnName("tipo_riesgo");
        });

        modelBuilder.Entity<Provisiones1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("provisiones_1");

            entity.Property(e => e.Clasificacion)
                .HasMaxLength(45)
                .HasColumnName("clasificacion");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasComment("AL DIA\n1 A15\n16 A 30")
                .HasColumnName("descripcion");
            entity.Property(e => e.DiasMax)
                .HasPrecision(10, 2)
                .HasComment("determina los dias maximos que entran en el rango")
                .HasColumnName("dias_max");
            entity.Property(e => e.DiasMin)
                .HasPrecision(5, 2)
                .HasComment("Determina los dias minimos que entran en el rango")
                .HasColumnName("dias_min");
            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Provision)
                .HasPrecision(5, 2)
                .HasComment("% de provisión que se aplicará")
                .HasColumnName("provision");
            entity.Property(e => e.TipoRiesgo)
                .HasMaxLength(45)
                .HasColumnName("tipo_riesgo");
        });

        modelBuilder.Entity<ProvisionesPersonal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("provisiones_personal")
                .HasCharSet("utf8mb4")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Clasificacion)
                .HasMaxLength(45)
                .HasColumnName("clasificacion");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasComment("AL DIA\n1 A15\n16 A 30")
                .HasColumnName("descripcion");
            entity.Property(e => e.DiasMax)
                .HasPrecision(10, 2)
                .HasComment("determina los dias maximos que entran en el rango")
                .HasColumnName("dias_max");
            entity.Property(e => e.DiasMin)
                .HasPrecision(5, 2)
                .HasComment("Determina los dias minimos que entran en el rango")
                .HasColumnName("dias_min");
            entity.Property(e => e.Provision)
                .HasPrecision(5, 2)
                .HasComment("% de provisión que se aplicará")
                .HasColumnName("provision");
            entity.Property(e => e.TipoRiesgo)
                .HasMaxLength(45)
                .HasColumnName("tipo_riesgo");
        });

        modelBuilder.Entity<Prueba>(entity =>
        {
            entity.HasKey(e => e.Ultimo).HasName("PRIMARY");

            entity.ToTable("prueba");

            entity.Property(e => e.Ultimo)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("ultimo");
        });

        modelBuilder.Entity<RangosEvaluacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("rangos_evaluacion");

            entity.HasIndex(e => new { e.PuntajeMin, e.PuntajeMax }, "puntaje_min").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
            entity.Property(e => e.PuntajeMax)
                .HasColumnType("int(11)")
                .HasColumnName("puntaje_max");
            entity.Property(e => e.PuntajeMin)
                .HasColumnType("int(11)")
                .HasColumnName("puntaje_min");
        });

        modelBuilder.Entity<Rubro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("rubros", tb => tb.HasComment("Tabla para los nombres de los rubros"));

            entity.HasIndex(e => e.Nombre, "nombre_UNIQUE").IsUnique();

            entity.HasIndex(e => e.NombreSistema, "nombre_sistema_UNIQUE").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(45)
                .HasComment("nombre a mostrar")
                .HasColumnName("nombre");
            entity.Property(e => e.NombreSistema)
                .HasMaxLength(45)
                .HasComment("nombres de los rubros actuales en sistema\n")
                .HasColumnName("nombre_sistema");
            entity.Property(e => e.SaldosSistema)
                .HasMaxLength(45)
                .HasColumnName("saldos_sistema");
        });

        modelBuilder.Entity<SaldosCartera>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("saldos_cartera");

            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("monto");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.SaldoTotal)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_total");
            entity.Property(e => e.SucursalAlta)
                .HasMaxLength(45)
                .HasColumnName("sucursal_alta")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
        });

        modelBuilder.Entity<Salida>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("salidas", tb => tb.HasComment("Controla las salidas de dinero en cada centro de acopio\n"))
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Anulada).HasColumnName("anulada");
            entity.Property(e => e.Concepto)
                .HasMaxLength(45)
                .HasColumnName("concepto");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
            entity.Property(e => e.Destino)
                .HasMaxLength(45)
                .HasColumnName("destino");
            entity.Property(e => e.DocRef)
                .HasMaxLength(45)
                .HasColumnName("doc_ref");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Monto)
                .HasPrecision(14, 2)
                .HasColumnName("monto");
            entity.Property(e => e.UsuarioRegistra)
                .HasMaxLength(45)
                .HasColumnName("usuario_registra");
        });

        modelBuilder.Entity<Saneado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("saneados", tb => tb.HasComment("tabla de control para creditos saneados"));

            entity.HasIndex(e => e.DesembolsoId, "fkdesembolso_saneados_idx");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.DesembolsoId).HasColumnName("desembolso_id");
            entity.Property(e => e.Dias)
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.FechaSaneado).HasColumnName("fecha_saneado");
            entity.Property(e => e.InteresSaneado)
                .HasPrecision(10, 2)
                .HasColumnName("interes_saneado");
            entity.Property(e => e.MontoSaneado)
                .HasPrecision(10, 2)
                .HasColumnName("monto_saneado");
        });

        modelBuilder.Entity<SectorEconomico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("sector_economico");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.ActividadEvaluacion)
                .HasMaxLength(45)
                .HasColumnName("actividad_evaluacion");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
            entity.Property(e => e.ValorEvaluacion)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("valor_evaluacion");
        });

        modelBuilder.Entity<SequelizeMetum>(entity =>
        {
            entity.HasKey(e => e.Name).HasName("PRIMARY");

            entity
                .HasCharSet("utf8")
                .UseCollation("utf8_unicode_ci");

            entity.HasIndex(e => e.Name, "name").IsUnique();

            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<SituacionCredito>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("situacion_credito", tb => tb.HasComment("Tabla de situacion credito segun conami"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
            entity.Property(e => e.Tipo)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<Solicitud>(entity =>
        {
            entity.HasKey(e => e.Idsolicitud).HasName("PRIMARY");

            entity
                .ToTable("solicitud", tb => tb.HasComment("Solicitu de credito"))
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Consecutivo, "fkSolConsecutio");

            entity.HasIndex(e => e.ClienteCod, "fkSoliCliente_idx");

            entity.HasIndex(e => e.IdSucursal, "fkSoliSucursal_idx");

            entity.Property(e => e.Idsolicitud)
                .HasColumnName("idsolicitud")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.Base)
                .HasPrecision(6, 2)
                .HasColumnName("base");
            entity.Property(e => e.CantCuotas)
                .HasColumnType("int(11)")
                .HasColumnName("cant_cuotas");
            entity.Property(e => e.CantCuotasAprobadas)
                .HasColumnType("int(11)")
                .HasColumnName("cant_cuotas_aprobadas");
            entity.Property(e => e.CedulaFiador)
                .HasMaxLength(16)
                .HasColumnName("cedula_fiador");
            entity.Property(e => e.CelularFiador)
                .HasMaxLength(9)
                .HasColumnName("celular_fiador");
            entity.Property(e => e.ClienteCod)
                .HasColumnType("int(11)")
                .HasColumnName("cliente_cod");
            entity.Property(e => e.Codsolicitud)
                .HasMaxLength(45)
                .HasComment("Format con siglas de la sucursal + consecutivo")
                .HasColumnName("codsolicitud");
            entity.Property(e => e.ComentarioDesembolsador)
                .HasMaxLength(200)
                .HasColumnName("comentario_desembolsador");
            entity.Property(e => e.ComentarioEvaluacion)
                .HasMaxLength(200)
                .HasColumnName("comentario_evaluacion");
            entity.Property(e => e.ComentarioPromotor)
                .HasMaxLength(200)
                .HasColumnName("comentario_promotor")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.Consecutivo)
                .HasColumnType("int(11)")
                .HasColumnName("consecutivo");
            entity.Property(e => e.CuotaAprobada)
                .HasPrecision(10, 2)
                .HasColumnName("cuota_aprobada");
            entity.Property(e => e.CuotaPuedePagar)
                .HasPrecision(10, 2)
                .HasColumnName("cuota_puede_pagar");
            entity.Property(e => e.Desembolsador)
                .HasMaxLength(45)
                .HasColumnName("desembolsador");
            entity.Property(e => e.DestinoCredito)
                .HasMaxLength(60)
                .HasColumnName("destino_credito");
            entity.Property(e => e.DirFiador)
                .HasMaxLength(100)
                .HasColumnName("dir_fiador");
            entity.Property(e => e.EntregaCedula)
                .HasDefaultValueSql("'0'")
                .HasColumnName("entrega_cedula");
            entity.Property(e => e.EntregaFactServicio)
                .HasDefaultValueSql("'0'")
                .HasColumnName("entrega_fact_servicio");
            entity.Property(e => e.EntregaFotoDomicilio)
                .HasDefaultValueSql("'0'")
                .HasColumnName("entrega_foto_domicilio");
            entity.Property(e => e.EntregaFotoGarantia)
                .HasDefaultValueSql("'0'")
                .HasColumnName("entrega_foto_garantia");
            entity.Property(e => e.EntregaFotoNegocio)
                .HasDefaultValueSql("'0'")
                .HasColumnName("entrega_foto_negocio");
            entity.Property(e => e.EntregaUbicacionGeo)
                .HasDefaultValueSql("'0'")
                .HasColumnName("entrega_ubicacion_geo");
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'RECIBIDA'")
                .HasColumnType("enum('ANULADA','RECIBIDA','ENVIADA','APROBADA','NEGADA','PENDIENTE','DESEMBOLSADA')")
                .HasColumnName("estado")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.EstadoCivilFiador)
                .HasMaxLength(45)
                .HasColumnName("estado_civil_fiador");
            entity.Property(e => e.FactorPeriodo)
                .HasColumnType("int(11)")
                .HasColumnName("factor_periodo");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.FechaDesembolso).HasColumnName("fecha_desembolso");
            entity.Property(e => e.FechaEvaluacion).HasColumnName("fecha_evaluacion");
            entity.Property(e => e.FechaFinal)
                .HasComment("Fecha vencimiento")
                .HasColumnName("fecha_final");
            entity.Property(e => e.FechaIngreso)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("fecha_ingreso");
            entity.Property(e => e.FechaInicial)
                .HasComment("Primer fecha de pago")
                .HasColumnName("fecha_inicial");
            entity.Property(e => e.FechaUltModificacion)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("timestamp")
                .HasColumnName("fecha_ult_modificacion");
            entity.Property(e => e.Gestor)
                .HasMaxLength(45)
                .HasColumnName("gestor");
            entity.Property(e => e.IdGestor)
                .HasColumnType("int(11)")
                .HasColumnName("id_gestor");
            entity.Property(e => e.IdModalidad)
                .HasColumnType("int(11)")
                .HasColumnName("id_modalidad");
            entity.Property(e => e.IdPromotor)
                .HasColumnType("int(11)")
                .HasColumnName("id_promotor");
            entity.Property(e => e.IdSectorEconomico)
                .HasColumnType("int(11)")
                .HasColumnName("id_sector_economico");
            entity.Property(e => e.IdSucursal)
                .HasColumnType("int(11)")
                .HasColumnName("id_sucursal");
            entity.Property(e => e.ModalidadCredito)
                .HasMaxLength(45)
                .HasColumnName("modalidad_credito");
            entity.Property(e => e.MontoAprobado)
                .HasPrecision(10, 2)
                .HasColumnName("monto_aprobado");
            entity.Property(e => e.MontoSolicitado)
                .HasPrecision(10, 2)
                .HasColumnName("monto_solicitado");
            entity.Property(e => e.NombreFiador)
                .HasMaxLength(60)
                .HasColumnName("nombre_fiador");
            entity.Property(e => e.OrigenEstado)
                .HasDefaultValueSql("'PROMOTORIA'")
                .HasComment("Para determinar donde se hizo el cambio de estado")
                .HasColumnType("enum('PROMOTORIA','COMITE','DESEMBOLSADOR','CLIENTE')")
                .HasColumnName("origen_estado");
            entity.Property(e => e.OrigenFondo)
                .HasMaxLength(45)
                .HasColumnName("origen_fondo");
            entity.Property(e => e.Periodo)
                .HasComment("1,7,15,30")
                .HasColumnType("int(11)")
                .HasColumnName("periodo");
            entity.Property(e => e.PeriodoDes)
                .HasMaxLength(45)
                .HasColumnName("periodo_des");
            entity.Property(e => e.PlazoAprobado)
                .HasPrecision(10, 2)
                .HasColumnName("plazo_aprobado");
            entity.Property(e => e.PlazoMeses)
                .HasPrecision(4, 2)
                .HasColumnName("plazo_meses");
            entity.Property(e => e.ProfesionFiador)
                .HasMaxLength(45)
                .HasColumnName("profesion_fiador");
            entity.Property(e => e.Programa)
                .HasMaxLength(45)
                .HasDefaultValueSql("'NORMAL'")
                .HasColumnName("programa");
            entity.Property(e => e.SectorEconomico)
                .HasMaxLength(45)
                .HasColumnName("sector_economico");
            entity.Property(e => e.SegFechaInicial).HasColumnName("seg_fecha_inicial");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.TasaIntAprobada)
                .HasPrecision(8, 6)
                .HasColumnName("tasa_int_aprobada");
            entity.Property(e => e.TasaIntCapac)
                .HasPrecision(8, 6)
                .HasColumnName("tasa_int_capac");
            entity.Property(e => e.TasaIntGastos)
                .HasPrecision(8, 6)
                .HasColumnName("tasa_int_gastos");
            entity.Property(e => e.TasaIntMant)
                .HasPrecision(8, 6)
                .HasColumnName("tasa_int_mant");
            entity.Property(e => e.TasaIntMensual)
                .HasPrecision(8, 6)
                .HasColumnName("tasa_int_mensual");
            entity.Property(e => e.TasaIntSeguro)
                .HasPrecision(8, 6)
                .HasColumnName("tasa_int_seguro");
            entity.Property(e => e.TasaMora)
                .HasPrecision(4, 2)
                .HasColumnName("tasa_mora");
            entity.Property(e => e.Tim)
                .HasPrecision(8, 2)
                .HasColumnName("tim");
            entity.Property(e => e.TipoGarantia)
                .HasDefaultValueSql("'4'")
                .HasColumnType("int(11)")
                .HasColumnName("tipo_garantia");
            entity.Property(e => e.TipoGarantiaDesc)
                .HasMaxLength(60)
                .HasColumnName("tipo_garantia_desc");
            entity.Property(e => e.UsuarioModifica)
                .HasMaxLength(45)
                .HasColumnName("usuario_modifica")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.UsuarioRegistra)
                .HasMaxLength(45)
                .HasComment("Es el mismo promotor")
                .HasColumnName("usuario_registra")
                .UseCollation("latin1_swedish_ci")
                .HasCharSet("latin1");
            entity.Property(e => e.ValorTotalGarantia)
                .HasPrecision(10, 2)
                .HasColumnName("valor_total_garantia");

            entity.HasOne(d => d.IdSucursalNavigation).WithMany(p => p.Solicituds)
                .HasForeignKey(d => d.IdSucursal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkSoliSucursal");
        });

        modelBuilder.Entity<Sucursal>(entity =>
        {
            entity.HasKey(e => e.Idsucursal).HasName("PRIMARY");

            entity.ToTable("sucursal", tb => tb.HasComment("Manejo de sucursales de la empresa	"));

            entity.Property(e => e.Idsucursal)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("idsucursal");
            entity.Property(e => e.Alias)
                .HasMaxLength(3)
                .IsFixedLength()
                .HasColumnName("alias");
            entity.Property(e => e.AvDepartamento)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("av_departamento");
            entity.Property(e => e.CodConami)
                .HasMaxLength(45)
                .HasComment("codigo de municipio de la conami")
                .HasColumnName("cod_conami");
            entity.Property(e => e.Departamento)
                .HasMaxLength(45)
                .HasColumnName("departamento");
            entity.Property(e => e.DepartamentoId)
                .HasColumnType("int(11)")
                .HasColumnName("departamento_id");
            entity.Property(e => e.DirSucursal)
                .HasMaxLength(100)
                .HasColumnName("dir_sucursal");
            entity.Property(e => e.Direccion)
                .HasMaxLength(45)
                .HasColumnName("direccion");
            entity.Property(e => e.Idempresa)
                .HasColumnType("int(11)")
                .HasColumnName("idempresa");
            entity.Property(e => e.MunicipioId)
                .HasColumnType("int(11)")
                .HasColumnName("municipio_id");
            entity.Property(e => e.NombreSucursal)
                .HasMaxLength(45)
                .HasColumnName("nombre_sucursal");
            entity.Property(e => e.Ruc)
                .HasMaxLength(45)
                .HasColumnName("ruc");
            entity.Property(e => e.Telefono)
                .HasMaxLength(45)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<SucursalUsuario>(entity =>
        {
            entity.HasKey(e => new { e.Idusuario, e.Idsucursal })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("sucursal_usuario", tb => tb.HasComment("Asignar que sucursales tiene acceso el usuario"));

            entity.HasIndex(e => e.Idsucursal, "fksucu_idx");

            entity.Property(e => e.Idusuario)
                .HasColumnType("int(11)")
                .HasColumnName("idusuario");
            entity.Property(e => e.Idsucursal)
                .HasColumnType("int(11)")
                .HasColumnName("idsucursal");
            entity.Property(e => e.Activo)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasComment("Determinar si el permiso está activo")
                .HasColumnName("activo");
            entity.Property(e => e.Predefinida)
                .HasColumnType("int(11)")
                .HasColumnName("predefinida");

            entity.HasOne(d => d.IdsucursalNavigation).WithMany(p => p.SucursalUsuarios)
                .HasForeignKey(d => d.Idsucursal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fksucu");

            entity.HasOne(d => d.IdusuarioNavigation).WithMany(p => p.SucursalUsuarios)
                .HasForeignKey(d => d.Idusuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkusu");
        });

        modelBuilder.Entity<Tcambio>(entity =>
        {
            entity.HasKey(e => e.Fecha).HasName("PRIMARY");

            entity
                .ToTable("tcambio")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Valor)
                .HasColumnType("double(6,4)")
                .HasColumnName("valor");
        });

        modelBuilder.Entity<TempCuotasCorte>(entity =>
        {
            entity.HasKey(e => e.Numcuota).HasName("PRIMARY");

            entity.ToTable("temp_cuotas_corte");

            entity.HasIndex(e => e.Cancelada, "cancelada");

            entity.HasIndex(e => e.EnMora, "en_mora");

            entity.HasIndex(e => e.FechaPago, "fecha_pago");

            entity.HasIndex(e => e.Numcuota, "numcuota");

            entity.Property(e => e.Numcuota)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("numcuota");
            entity.Property(e => e.Cancelada)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("cancelada");
            entity.Property(e => e.Comisiones)
                .HasPrecision(10, 2)
                .HasColumnName("comisiones");
            entity.Property(e => e.DesembolsoId).HasColumnName("desembolso_id");
            entity.Property(e => e.EnMora).HasColumnName("en_mora");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.FechaUltPago).HasColumnName("fecha_ult_pago");
            entity.Property(e => e.Interes)
                .HasPrecision(10, 2)
                .HasColumnName("interes");
            entity.Property(e => e.Pagoscomi)
                .HasPrecision(10, 2)
                .HasColumnName("pagoscomi");
            entity.Property(e => e.Pagosint)
                .HasPrecision(10, 2)
                .HasColumnName("pagosint");
            entity.Property(e => e.Pagospp)
                .HasPrecision(10, 2)
                .HasColumnName("pagospp");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasColumnName("pp");
        });

        modelBuilder.Entity<TipoDocumento>(entity =>
        {
            entity.HasKey(e => e.IdTipoDocumento).HasName("PRIMARY");

            entity.ToTable("tipo_documento");

            entity.HasIndex(e => e.Codigo, "codigo").IsUnique();

            entity.Property(e => e.IdTipoDocumento)
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_documento");
            entity.Property(e => e.Codigo)
                .HasMaxLength(45)
                .HasColumnName("codigo");
            entity.Property(e => e.Valor)
                .HasMaxLength(200)
                .HasColumnName("valor");
        });

        modelBuilder.Entity<TipoGarantium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tipo_garantia", tb => tb.HasComment("catalogo de garantias"))
                .HasCharSet("utf8mb4")
                .UseCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasColumnName("descripcion");
            entity.Property(e => e.Tipo)
                .HasMaxLength(45)
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<TipoPersona>(entity =>
        {
            entity.HasKey(e => e.IdTipoPersona).HasName("PRIMARY");

            entity.ToTable("tipo_persona");

            entity.HasIndex(e => e.Codigo, "codigo").IsUnique();

            entity.Property(e => e.IdTipoPersona)
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_persona");
            entity.Property(e => e.Codigo)
                .HasMaxLength(45)
                .HasColumnName("codigo");
            entity.Property(e => e.Valor)
                .HasMaxLength(100)
                .HasColumnName("valor");
        });

        modelBuilder.Entity<TmpAbono>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tmp_abono", tb => tb.HasComment("tabla temporal para guardar pruebas de abono"));

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Codigo)
                .HasColumnType("int(11)")
                .HasColumnName("codigo");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.FechaInsertado)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("fecha_insertado");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasColumnName("monto");
        });

        modelBuilder.Entity<Trabajo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("trabajos", tb => tb.HasComment("Lista y detalle de trabajos realizados"));

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Contacto)
                .HasMaxLength(45)
                .HasColumnName("contacto");
            entity.Property(e => e.Estimado)
                .HasPrecision(10, 2)
                .HasColumnName("estimado");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.FechaSolucion).HasColumnName("fecha_solucion");
            entity.Property(e => e.Problema)
                .HasMaxLength(150)
                .HasColumnName("problema");
            entity.Property(e => e.Solucionado).HasColumnName("solucionado");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal");
        });

        modelBuilder.Entity<Vencido>(entity =>
        {
            entity.HasKey(e => e.DesembolsoId).HasName("PRIMARY");

            entity.ToTable("vencidos", tb => tb.HasComment("Tabla para el control de los creditos que pasan a vencidos"));

            entity.Property(e => e.DesembolsoId).HasColumnName("desembolso_id");
            entity.Property(e => e.CantCuotas)
                .HasColumnType("int(11)")
                .HasColumnName("cant_cuotas");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Interes)
                .HasPrecision(10, 2)
                .HasColumnName("interes");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Principal)
                .HasPrecision(10, 2)
                .HasColumnName("principal");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasColumnName("seguro");
        });

        modelBuilder.Entity<Ventanilla>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("ventanilla", tb => tb.HasComment("Lista de ventanillas"));

            entity.HasIndex(e => e.IdSucursal, "fkventaSucursal_idx");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.IdSucursal)
                .HasColumnType("int(11)")
                .HasColumnName("id_sucursal");
            entity.Property(e => e.NombreVentanilla)
                .HasMaxLength(45)
                .HasColumnName("nombre_ventanilla");

            entity.HasOne(d => d.IdSucursalNavigation).WithMany(p => p.InverseIdSucursalNavigation)
                .HasForeignKey(d => d.IdSucursal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkventaSucursal");
        });

        modelBuilder.Entity<Vwabono>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwabonos");

            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("capacitacion");
            entity.Property(e => e.Codabono)
                .HasColumnType("int(11)")
                .HasColumnName("codabono");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Dias)
                .HasColumnType("bigint(11)")
                .HasColumnName("dias");
            entity.Property(e => e.Doc)
                .HasMaxLength(45)
                .HasColumnName("doc")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Hora)
                .HasColumnType("time")
                .HasColumnName("hora");
            entity.Property(e => e.Idabono)
                .HasColumnName("idabono")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("intereses recuperados")
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Monto pagado total")
                .HasColumnName("monto");
            entity.Property(e => e.Mora)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("mora total recuperada")
                .HasColumnName("mora");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Cuanto de la mora total recuperada era mora pendiente, para hacer la reversion")
                .HasColumnName("mora_pend");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Numdesembolso)
                .HasMaxLength(45)
                .HasComment("codigo del desembolso combinado con la sucursal")
                .HasColumnName("numdesembolso")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("principal recuperado")
                .HasColumnName("pp");
            entity.Property(e => e.Recaudador)
                .HasMaxLength(45)
                .HasColumnName("recaudador")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
            entity.Property(e => e.SituacionCartera)
                .HasMaxLength(45)
                .HasComment("CORRIENTE, VENCIDA, SANEADA, PRORROGADA, REESTRUCTURADA")
                .HasColumnName("situacion_cartera")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Tipo)
                .HasDefaultValueSql("'NORMAL'")
                .HasComment("NORMAL= CP (creditos personales), L (limay) y numeros\\nSaneados = N\\nNotas = N")
                .HasColumnType("enum('NORMAL','SANEADO','NOTA')")
                .HasColumnName("tipo")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Ultimo)
                .HasColumnType("int(1)")
                .HasColumnName("ultimo");
        });

        modelBuilder.Entity<Vwabonosr>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwabonosr");

            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("capacitacion");
            entity.Property(e => e.Codabono)
                .HasColumnType("int(11)")
                .HasColumnName("codabono");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Dias)
                .HasColumnType("bigint(11)")
                .HasColumnName("dias");
            entity.Property(e => e.Doc)
                .HasMaxLength(45)
                .HasDefaultValueSql("''")
                .HasColumnName("doc")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.FechaDesembolso).HasColumnName("fecha_desembolso");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Gestor)
                .HasMaxLength(45)
                .HasColumnName("gestor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Idabono)
                .HasColumnName("idabono")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("intereses recuperados")
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Mora)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("mora total recuperada")
                .HasColumnName("mora");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Cuanto de la mora total recuperada era mora pendiente, para hacer la reversion")
                .HasColumnName("mora_pend");
            entity.Property(e => e.Municipio)
                .HasMaxLength(45)
                .HasColumnName("municipio")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("principal recuperado")
                .HasColumnName("pp");
            entity.Property(e => e.Promotor)
                .HasMaxLength(45)
                .HasColumnName("promotor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Recaudador)
                .HasMaxLength(45)
                .HasColumnName("recaudador")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
            entity.Property(e => e.SituacionCartera)
                .HasMaxLength(45)
                .HasComment("CORRIENTE, VENCIDA, SANEADA, PRORROGADA, REESTRUCTURADA")
                .HasColumnName("situacion_cartera")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Tipo)
                .HasMaxLength(7)
                .HasColumnName("tipo")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Ventanilla)
                .HasMaxLength(100)
                .HasColumnName("ventanilla")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
        });

        modelBuilder.Entity<VwabonosrEsteli>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwabonosr_esteli");

            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("capacitacion");
            entity.Property(e => e.Codabono)
                .HasColumnType("int(11)")
                .HasColumnName("codabono");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Doc)
                .HasMaxLength(45)
                .HasDefaultValueSql("''")
                .HasColumnName("doc")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.FechaDesembolso).HasColumnName("fecha_desembolso");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Idabono)
                .HasColumnName("idabono")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("intereses recuperados")
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Mora)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("mora total recuperada")
                .HasColumnName("mora");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Cuanto de la mora total recuperada era mora pendiente, para hacer la reversion")
                .HasColumnName("mora_pend");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("principal recuperado")
                .HasColumnName("pp");
            entity.Property(e => e.Recaudador)
                .HasMaxLength(45)
                .HasColumnName("recaudador")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
        });

        modelBuilder.Entity<VwcarteraGestor>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwcartera_gestor");

            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Codigo)
                .HasMaxLength(45)
                .HasComment("codigo del desembolso combinado con la sucursal")
                .HasColumnName("codigo")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Gestor)
                .HasMaxLength(45)
                .HasColumnName("gestor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Intereses)
                .HasPrecision(32, 2)
                .HasColumnName("intereses");
            entity.Property(e => e.MontoDesembolsado)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("monto_desembolsado");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Principal)
                .HasPrecision(32, 2)
                .HasColumnName("principal");
            entity.Property(e => e.Rubros)
                .HasPrecision(35, 2)
                .HasColumnName("rubros");
            entity.Property(e => e.SaldoTotal)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_total");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
        });

        modelBuilder.Entity<VwclientesInactivo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwclientes_inactivos");

            entity.Property(e => e.CantDesemb)
                .HasColumnType("bigint(21)")
                .HasColumnName("cant_desemb");
            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Celular)
                .HasMaxLength(9)
                .HasColumnName("celular")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Dias)
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.Direccion)
                .HasMaxLength(150)
                .HasColumnName("direccion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Empresa)
                .HasMaxLength(45)
                .HasColumnName("empresa");
            entity.Property(e => e.Monto)
                .HasMaxLength(256)
                .HasColumnName("monto")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Saldo)
                .HasPrecision(32, 2)
                .HasColumnName("saldo");
            entity.Property(e => e.SucursalAlta)
                .HasMaxLength(45)
                .HasColumnName("sucursal_alta")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.UltDesemb).HasColumnName("ult_desemb");
            entity.Property(e => e.UltPromotor)
                .HasMaxLength(341)
                .HasColumnName("ult_promotor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
        });

        modelBuilder.Entity<Vwcontrolcobrostemp>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwcontrolcobrostemp");

            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.CelularCobra)
                .HasMaxLength(45)
                .HasComment("Celular con el que se realizó el cobro")
                .HasColumnName("celular_cobra");
            entity.Property(e => e.Cobrador)
                .HasMaxLength(45)
                .HasColumnName("cobrador");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.FechaIngreso)
                .HasColumnType("timestamp")
                .HasColumnName("fecha_ingreso");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasColumnName("monto");
            entity.Property(e => e.NoDoc)
                .HasMaxLength(45)
                .HasColumnName("no_doc");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
        });

        modelBuilder.Entity<Vwcuota>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwcuotas");

            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Barrio)
                .HasMaxLength(45)
                .HasColumnName("barrio")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Cancelada)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("cancelada")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Celular)
                .HasMaxLength(9)
                .HasColumnName("celular")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Condicion)
                .HasMaxLength(45)
                .HasDefaultValueSql("'NV'")
                .HasComment("0=Nuevo\\\\\\\\\\\\\\\\n1=Represtamo (otro desembolso seguido del anterior)\\\\\\\\\\\\\\\\n2=Reactivacion (despues de 6 meses sin desembolsarle)")
                .HasColumnName("condicion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Desembolsador)
                .HasMaxLength(45)
                .HasColumnName("desembolsador")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.DesembolsoId)
                .HasColumnName("desembolso_id")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Direccion)
                .HasMaxLength(150)
                .HasColumnName("direccion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Direccione)
                .HasMaxLength(120)
                .HasDefaultValueSql("''")
                .HasColumnName("direccione");
            entity.Property(e => e.Empresa)
                .HasMaxLength(45)
                .HasColumnName("empresa");
            entity.Property(e => e.FechaDesemb).HasColumnName("fecha_desemb");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.FechaUltPago)
                .HasComment("fecha que realizo el ultimo pago para calculo de mora")
                .HasColumnName("fecha_ult_pago");
            entity.Property(e => e.FechaVence).HasColumnName("fecha_vence");
            entity.Property(e => e.FormaRecuperacion)
                .HasMaxLength(45)
                .HasDefaultValueSql("'RECUPERACION NORMAL'")
                .HasColumnName("forma_recuperacion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.IntMora)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("int_mora");
            entity.Property(e => e.Interes)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("interes");
            entity.Property(e => e.MontoDesembolsado)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("monto_desembolsado");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasComment("Guarda la mora que hay que cobrar por el saldo del desembolso")
                .HasColumnName("mora_pend");
            entity.Property(e => e.Negocio)
                .HasMaxLength(45)
                .HasColumnName("negocio")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.No)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("no");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Numcuota)
                .HasColumnType("int(11)")
                .HasColumnName("numcuota");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
            entity.Property(e => e.Oficial)
                .HasMaxLength(45)
                .HasColumnName("oficial")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("pp");
            entity.Property(e => e.Promotor)
                .HasMaxLength(45)
                .HasColumnName("promotor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Ruc)
                .HasMaxLength(45)
                .HasDefaultValueSql("''")
                .HasColumnName("ruc");
            entity.Property(e => e.Saldo)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo");
            entity.Property(e => e.SaldoCapacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_capacitacion");
            entity.Property(e => e.SaldoCredito)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldoCredito");
            entity.Property(e => e.SaldoGastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_gastosadmin");
            entity.Property(e => e.SaldoIntereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_intereses");
            entity.Property(e => e.SaldoMant)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_mant");
            entity.Property(e => e.SaldoMora)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_mora");
            entity.Property(e => e.SaldoSeguro)
                .HasPrecision(10, 2)
                .HasColumnName("saldo_seguro");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Tel1)
                .HasMaxLength(45)
                .HasDefaultValueSql("''")
                .HasColumnName("tel1");
            entity.Property(e => e.Tel2)
                .HasMaxLength(45)
                .HasDefaultValueSql("''")
                .HasColumnName("tel2");
            entity.Property(e => e.UltFechaPago)
                .HasComment("Fecha que se realizo el ultimo pago, para calcular dias en mora")
                .HasColumnName("ult_fecha_pago");
            entity.Property(e => e.ValorCuota)
                .HasPrecision(15, 2)
                .HasColumnName("valor_cuota");
        });

        modelBuilder.Entity<Vwdesembolso>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwdesembolsos");

            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.CantPagos)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("cant_pagos");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Celular)
                .HasMaxLength(9)
                .HasColumnName("celular")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.ClienteCod)
                .HasColumnType("int(11)")
                .HasColumnName("cliente_cod");
            entity.Property(e => e.Condicion)
                .HasMaxLength(45)
                .HasDefaultValueSql("'NV'")
                .HasComment("0=Nuevo\\\\\\\\\\\\\\\\n1=Represtamo (otro desembolso seguido del anterior)\\\\\\\\\\\\\\\\n2=Reactivacion (despues de 6 meses sin desembolsarle)")
                .HasColumnName("condicion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Desembolsador)
                .HasMaxLength(45)
                .HasDefaultValueSql("''")
                .HasColumnName("desembolsador")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Direccion)
                .HasMaxLength(150)
                .HasColumnName("direccion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Empresa)
                .HasMaxLength(45)
                .HasColumnName("empresa");
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'PENDIENTE'")
                .HasComment("pendiente(VIGENTE)\\ncancelado")
                .HasColumnType("enum('PENDIENTE','CANCELADO')")
                .HasColumnName("estado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.EstadoCartera)
                .HasDefaultValueSql("'CORRIENTE'")
                .HasComment("corresponde a la situacion del credito\\\\ncorriente, vencida, saneada, reestructurada, prorrogado")
                .HasColumnType("enum('CORRIENTE','VENCIDO','JUDICIAL','INCOBRABLE','REESTRUCTURADO','ASUNCION DE ADEUDO','SANEADO')")
                .HasColumnName("estado_cartera")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.EstadoDesembolso)
                .HasDefaultValueSql("'PENDIENTE'")
                .HasComment("pendiente(VIGENTE)\\ncancelado")
                .HasColumnType("enum('PENDIENTE','CANCELADO')")
                .HasColumnName("estado_desembolso")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.FechaPagoIni).HasColumnName("fecha_pago_ini");
            entity.Property(e => e.FechaVence).HasColumnName("fecha_vence");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Iddesembolso)
                .HasColumnName("iddesembolso")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.IntMora)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("int_mora");
            entity.Property(e => e.InteresTotal)
                .HasPrecision(8, 6)
                .HasDefaultValueSql("'0.000000'")
                .HasColumnName("interes_total");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("monto");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasColumnName("mora_pend");
            entity.Property(e => e.Negocio)
                .HasMaxLength(45)
                .HasColumnName("negocio")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
            entity.Property(e => e.Oficial)
                .HasMaxLength(45)
                .HasColumnName("oficial")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Plazo)
                .HasDefaultValueSql("'0'")
                .HasComment("cantidad de cuotas")
                .HasColumnType("int(11)")
                .HasColumnName("plazo");
            entity.Property(e => e.Promotor)
                .HasMaxLength(45)
                .HasColumnName("promotor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Saldo)
                .HasPrecision(37, 2)
                .HasColumnName("saldo");
            entity.Property(e => e.SaldoVigente)
                .HasPrecision(32, 2)
                .HasColumnName("saldo_vigente");
            entity.Property(e => e.Saneado)
                .HasMaxLength(2)
                .HasDefaultValueSql("''")
                .HasColumnName("saneado")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .HasDefaultValueSql("''")
                .HasColumnName("sexo")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Tasa)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tasa");
            entity.Property(e => e.TasaT)
                .HasPrecision(8, 2)
                .HasColumnName("tasa_t");
            entity.Property(e => e.Tc)
                .HasPrecision(6, 4)
                .HasColumnName("tc");
            entity.Property(e => e.UltFechaPago)
                .HasComment("Fecha que se realizo el ultimo pago, para calcular dias en mora")
                .HasColumnName("ult_fecha_pago");
            entity.Property(e => e.UltFechaVence).HasColumnName("ult_fecha_vence");
            entity.Property(e => e.Vencido)
                .HasMaxLength(2)
                .HasDefaultValueSql("''")
                .HasColumnName("vencido")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Ventanilla)
                .HasMaxLength(100)
                .HasColumnName("ventanilla")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
        });

        modelBuilder.Entity<VwdesembolsosEsteli>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwdesembolsos_esteli");

            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.CantPagos)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("cant_pagos");
            entity.Property(e => e.Capacitacion)
                .HasPrecision(10, 2)
                .HasColumnName("capacitacion");
            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Celular)
                .HasMaxLength(9)
                .HasColumnName("celular")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.ClienteCod)
                .HasColumnType("int(11)")
                .HasColumnName("cliente_cod");
            entity.Property(e => e.Direccion)
                .HasMaxLength(150)
                .HasColumnName("direccion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Empresa)
                .HasMaxLength(45)
                .HasColumnName("empresa");
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'PENDIENTE'")
                .HasComment("pendiente(VIGENTE)\\ncancelado")
                .HasColumnType("enum('PENDIENTE','CANCELADO')")
                .HasColumnName("estado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.EstadoCartera)
                .HasDefaultValueSql("'CORRIENTE'")
                .HasComment("corresponde a la situacion del credito\\\\ncorriente, vencida, saneada, reestructurada, prorrogado")
                .HasColumnType("enum('CORRIENTE','VENCIDO','JUDICIAL','INCOBRABLE','REESTRUCTURADO','ASUNCION DE ADEUDO','SANEADO')")
                .HasColumnName("estado_cartera")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.EstadoDesembolso)
                .HasDefaultValueSql("'PENDIENTE'")
                .HasComment("pendiente(VIGENTE)\\ncancelado")
                .HasColumnType("enum('PENDIENTE','CANCELADO')")
                .HasColumnName("estado_desembolso")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.FechaVence).HasColumnName("fecha_vence");
            entity.Property(e => e.Gastosadmin)
                .HasPrecision(10, 2)
                .HasColumnName("gastosadmin");
            entity.Property(e => e.Iddesembolso)
                .HasColumnName("iddesembolso")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.IntMora)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("int_mora");
            entity.Property(e => e.InteresTotal)
                .HasPrecision(8, 6)
                .HasDefaultValueSql("'0.000000'")
                .HasColumnName("interes_total");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("intereses");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("monto");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasColumnName("mora_pend");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
            entity.Property(e => e.Plazo)
                .HasDefaultValueSql("'0'")
                .HasComment("cantidad de cuotas")
                .HasColumnType("int(11)")
                .HasColumnName("plazo");
            entity.Property(e => e.Promotor)
                .HasMaxLength(45)
                .HasColumnName("promotor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Saldo)
                .HasPrecision(37, 2)
                .HasColumnName("saldo");
            entity.Property(e => e.SaldoVigente)
                .HasPrecision(32, 2)
                .HasColumnName("saldo_vigente");
            entity.Property(e => e.Saneado)
                .HasMaxLength(2)
                .HasDefaultValueSql("''")
                .HasColumnName("saneado")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Tasa)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tasa");
            entity.Property(e => e.TasaT)
                .HasPrecision(8, 2)
                .HasColumnName("tasa_t");
            entity.Property(e => e.Tc)
                .HasPrecision(6, 4)
                .HasColumnName("tc");
            entity.Property(e => e.UltFechaPago)
                .HasComment("Fecha que se realizo el ultimo pago, para calcular dias en mora")
                .HasColumnName("ult_fecha_pago");
            entity.Property(e => e.Vencido)
                .HasMaxLength(2)
                .HasDefaultValueSql("''")
                .HasColumnName("vencido")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<VwdesembolsosSistema>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwdesembolsos_sistema");

            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.CantPagos)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("cant_pagos");
            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.ClienteCod)
                .HasColumnType("int(11)")
                .HasColumnName("cliente_cod");
            entity.Property(e => e.Codigo)
                .HasMaxLength(45)
                .HasComment("codigo del desembolso combinado con la sucursal")
                .HasColumnName("codigo")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Condicion)
                .HasMaxLength(45)
                .HasDefaultValueSql("'NV'")
                .HasComment("0=Nuevo\\\\\\\\\\\\\\\\n1=Represtamo (otro desembolso seguido del anterior)\\\\\\\\\\\\\\\\n2=Reactivacion (despues de 6 meses sin desembolsarle)")
                .HasColumnName("condicion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Desembolsador)
                .HasMaxLength(45)
                .HasColumnName("desembolsador")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Empresa)
                .HasMaxLength(45)
                .HasColumnName("empresa");
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'PENDIENTE'")
                .HasComment("pendiente(VIGENTE)\\ncancelado")
                .HasColumnType("enum('PENDIENTE','CANCELADO')")
                .HasColumnName("estado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.EstadoCartera)
                .HasDefaultValueSql("'CORRIENTE'")
                .HasComment("corresponde a la situacion del credito\\\\ncorriente, vencida, saneada, reestructurada, prorrogado")
                .HasColumnType("enum('CORRIENTE','VENCIDO','JUDICIAL','INCOBRABLE','REESTRUCTURADO','ASUNCION DE ADEUDO','SANEADO')")
                .HasColumnName("estado_cartera")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.FechaVence).HasColumnName("fecha_vence");
            entity.Property(e => e.FormaRecuperacion)
                .HasMaxLength(45)
                .HasDefaultValueSql("'RECUPERACION NORMAL'")
                .HasColumnName("forma_recuperacion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Gestor)
                .HasMaxLength(45)
                .HasColumnName("gestor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Iddesembolso)
                .HasColumnName("iddesembolso")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("monto");
            entity.Property(e => e.Mora)
                .HasPrecision(10, 2)
                .HasColumnName("mora");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
            entity.Property(e => e.Plazo)
                .HasDefaultValueSql("'0'")
                .HasComment("cantidad de cuotas")
                .HasColumnType("int(11)")
                .HasColumnName("plazo");
            entity.Property(e => e.Programa)
                .HasMaxLength(45)
                .HasDefaultValueSql("'NORMAL'")
                .HasColumnName("programa")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Promotor)
                .HasMaxLength(45)
                .HasColumnName("promotor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Saldo)
                .HasPrecision(11, 2)
                .HasColumnName("saldo");
            entity.Property(e => e.Saneado)
                .HasMaxLength(2)
                .HasDefaultValueSql("''")
                .HasColumnName("saneado")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.TasaT)
                .HasPrecision(8, 2)
                .HasColumnName("tasa_t");
            entity.Property(e => e.Vencido)
                .HasMaxLength(2)
                .HasDefaultValueSql("''")
                .HasColumnName("vencido")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
        });

        modelBuilder.Entity<VwdiaTrabajo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwdia_trabajo");

            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'ABIERTO'")
                .HasColumnType("enum('ABIERTO','CERRADO')")
                .HasColumnName("estado");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.NombreSucursal)
                .HasMaxLength(45)
                .HasColumnName("nombre_sucursal");
        });

        modelBuilder.Entity<Vwestadocuentum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwestadocuenta");

            entity.Property(e => e.CapacRecup)
                .HasPrecision(10, 2)
                .HasColumnName("capac_recup");
            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Cliente)
                .HasMaxLength(100)
                .HasColumnName("cliente")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.ClienteCod)
                .HasColumnType("int(11)")
                .HasColumnName("cliente_cod");
            entity.Property(e => e.Codabono)
                .HasColumnType("bigint(11)")
                .HasColumnName("codabono");
            entity.Property(e => e.Direccion)
                .HasMaxLength(120)
                .HasDefaultValueSql("''")
                .HasColumnName("direccion");
            entity.Property(e => e.Empresa)
                .HasMaxLength(45)
                .HasColumnName("empresa");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.FechaPago).HasColumnName("fecha_pago");
            entity.Property(e => e.FechaVence).HasColumnName("fecha_vence");
            entity.Property(e => e.GastosRecup)
                .HasPrecision(10, 2)
                .HasColumnName("gastos_recup");
            entity.Property(e => e.Iddesembolso)
                .HasColumnName("iddesembolso")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.InteresRecup)
                .HasPrecision(10, 2)
                .HasColumnName("interes_recup");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("intereses");
            entity.Property(e => e.MantRecup)
                .HasPrecision(10, 2)
                .HasColumnName("mant_recup");
            entity.Property(e => e.Mantenimiento)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("mantenimiento");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("monto");
            entity.Property(e => e.MoraRecup)
                .HasPrecision(10, 2)
                .HasColumnName("mora_recup");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
            entity.Property(e => e.PrincipalRecup)
                .HasPrecision(10, 2)
                .HasColumnName("principal_recup");
            entity.Property(e => e.Promotor)
                .HasMaxLength(45)
                .HasDefaultValueSql("''")
                .HasColumnName("promotor")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Ruc)
                .HasMaxLength(45)
                .HasDefaultValueSql("''")
                .HasColumnName("ruc");
            entity.Property(e => e.SaldoTotal)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_total");
            entity.Property(e => e.Seguro)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("seguro");
            entity.Property(e => e.SeguroRecup)
                .HasPrecision(10, 2)
                .HasColumnName("seguro_recup");
            entity.Property(e => e.Tel1)
                .HasMaxLength(45)
                .HasDefaultValueSql("''")
                .HasColumnName("tel1");
            entity.Property(e => e.Tel2)
                .HasMaxLength(45)
                .HasDefaultValueSql("''")
                .HasColumnName("tel2");
            entity.Property(e => e.Tipo)
                .HasDefaultValueSql("'NORMAL'")
                .HasComment("NORMAL= CP (creditos personales), L (limay) y numeros\\nSaneados = N\\nNotas = N")
                .HasColumnType("enum('NORMAL','SANEADO','NOTA')")
                .HasColumnName("tipo")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.TotalAbonado)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Monto pagado total")
                .HasColumnName("total_abonado");
        });

        modelBuilder.Entity<VwiccCartera>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwicc_cartera");

            entity.Property(e => e.CantidadCuotas)
                .HasColumnType("int(11)")
                .HasColumnName("cantidad_cuotas");
            entity.Property(e => e.CantidadProrrogas)
                .HasColumnType("int(1)")
                .HasColumnName("cantidad_prorrogas");
            entity.Property(e => e.ComisionAcumuladasPorCobrar)
                .HasColumnType("int(1)")
                .HasColumnName("comision_acumuladas_por_cobrar");
            entity.Property(e => e.CtaContable)
                .HasMaxLength(0)
                .HasDefaultValueSql("''")
                .IsFixedLength()
                .HasColumnName("cta_contable")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.CuotasVencidas)
                .HasColumnType("int(11)")
                .HasColumnName("cuotas_vencidas");
            entity.Property(e => e.Dias)
                .HasComment("dias de vencido")
                .HasColumnType("int(11)")
                .HasColumnName("dias");
            entity.Property(e => e.DiasMoraInteres)
                .HasComment("dias de vencido")
                .HasColumnType("int(11)")
                .HasColumnName("dias_mora_interes");
            entity.Property(e => e.DiasMoraPrincipal)
                .HasComment("dias de vencido")
                .HasColumnType("int(11)")
                .HasColumnName("dias_mora_principal");
            entity.Property(e => e.FechaEstado).HasColumnName("fecha_estado");
            entity.Property(e => e.FechaOtorgamiento).HasColumnName("fecha_otorgamiento");
            entity.Property(e => e.FechaUltimaProrroga)
                .HasMaxLength(0)
                .IsFixedLength()
                .HasColumnName("fecha_ultima_prorroga");
            entity.Property(e => e.FechaVencimientoCredito).HasColumnName("fecha_vencimiento_credito");
            entity.Property(e => e.IdAnalista)
                .HasMaxLength(16)
                .HasComment("cedula del analista (promotor) debe coincidir con el campo promotor")
                .HasColumnName("id_analista")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.IdClasificacionCredito)
                .HasMaxLength(1)
                .IsFixedLength()
                .HasComment("1 0 a15\n2 16  30\n3 31 60\n4 61 90\n5 > 90")
                .HasColumnName("id_clasificacion_credito");
            entity.Property(e => e.IdCredito)
                .HasMaxLength(15)
                .HasDefaultValueSql("''")
                .HasColumnName("id_credito")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.IdCreditoAnterior)
                .HasMaxLength(0)
                .HasDefaultValueSql("''")
                .IsFixedLength()
                .HasColumnName("id_credito_anterior")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.IdCreditoGrupo)
                .HasMaxLength(0)
                .HasDefaultValueSql("''")
                .IsFixedLength()
                .HasColumnName("id_credito_grupo")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.IdDestinoCredito)
                .HasColumnType("int(11)")
                .HasColumnName("id_destino_credito");
            entity.Property(e => e.IdEstadoCredito)
                .HasComment("6 Activo\\n7 Cancelado\n10 Saneado")
                .HasColumnType("int(11)")
                .HasColumnName("id_estado_credito");
            entity.Property(e => e.IdGarantia)
                .HasColumnType("int(1)")
                .HasColumnName("id_garantia");
            entity.Property(e => e.IdLinea)
                .HasColumnType("int(1)")
                .HasColumnName("id_linea");
            entity.Property(e => e.IdMetAtencion)
                .HasColumnType("int(1)")
                .HasColumnName("id_met_atencion");
            entity.Property(e => e.IdModalidadCredito)
                .HasColumnType("int(1)")
                .HasColumnName("id_modalidad_credito");
            entity.Property(e => e.IdMoneda)
                .HasDefaultValueSql("'1'")
                .HasComment("1 Nacional Mto valor\n2 Nacional sin Mto\n3 Extranjera")
                .HasColumnType("int(11)")
                .HasColumnName("id_moneda");
            entity.Property(e => e.IdMonedaLinea)
                .HasColumnType("int(1)")
                .HasColumnName("id_moneda_linea");
            entity.Property(e => e.IdMunicipio)
                .HasComment("CAMBIAR A VARCHAR(8)")
                .HasColumnType("int(11)")
                .HasColumnName("id_municipio");
            entity.Property(e => e.IdOficina)
                .HasComment("codigo de la sucursal")
                .HasColumnType("int(11)")
                .HasColumnName("id_oficina");
            entity.Property(e => e.IdOrigenRecursos)
                .HasColumnType("int(1)")
                .HasColumnName("id_origen_recursos");
            entity.Property(e => e.IdPeriodoCobroInteres)
                .HasColumnType("int(1)")
                .HasColumnName("id_periodo_cobro_interes");
            entity.Property(e => e.IdPeriodoCobroPrincipal)
                .HasColumnType("int(1)")
                .HasColumnName("id_periodo_cobro_principal");
            entity.Property(e => e.IdSectorEconomico)
                .HasColumnType("int(1)")
                .HasColumnName("id_sector_economico");
            entity.Property(e => e.IdSindicado)
                .HasMaxLength(0)
                .HasDefaultValueSql("''")
                .IsFixedLength()
                .HasColumnName("id_sindicado")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.IdSituacionCredito)
                .HasComment("1 Vigente\n2 Prorrogado\n3 Reestructurado\n4 Vencido\n5 Cobro Judicial\n6 Saneado")
                .HasColumnType("int(11)")
                .HasColumnName("id_situacion_credito");
            entity.Property(e => e.IdTipoAgrupacionCredito)
                .HasColumnType("int(1)")
                .HasColumnName("id_tipo_agrupacion_credito");
            entity.Property(e => e.IdTipoCredito)
                .HasColumnType("int(1)")
                .HasColumnName("id_tipo_credito");
            entity.Property(e => e.IdTipoZona)
                .HasComment("1 Urbana\\n2 Rural")
                .HasColumnType("int(11)")
                .HasColumnName("id_tipo_zona");
            entity.Property(e => e.InteresCorriente)
                .HasPrecision(10, 2)
                .HasColumnName("interes_corriente");
            entity.Property(e => e.InteresVencidos)
                .HasPrecision(10, 2)
                .HasColumnName("interes_vencidos");
            entity.Property(e => e.MontoAdjudicacionCredito)
                .HasColumnType("int(1)")
                .HasColumnName("monto_adjudicacion_credito");
            entity.Property(e => e.MtoEnMora)
                .HasPrecision(10, 2)
                .HasColumnName("mto_en_mora");
            entity.Property(e => e.MtoInteresesPorVencer030)
                .HasPrecision(10, 2)
                .HasColumnName("mto_intereses_por_vencer_030");
            entity.Property(e => e.MtoInteresesPorVencer060)
                .HasPrecision(10, 2)
                .HasColumnName("mto_intereses_por_vencer_060");
            entity.Property(e => e.MtoInteresesPorVencer090)
                .HasPrecision(10, 2)
                .HasColumnName("mto_intereses_por_vencer_090");
            entity.Property(e => e.MtoInteresesPorVencer120)
                .HasPrecision(10, 2)
                .HasColumnName("mto_intereses_por_vencer_120");
            entity.Property(e => e.MtoInteresesPorVencer180)
                .HasPrecision(10, 2)
                .HasColumnName("mto_intereses_por_vencer_180");
            entity.Property(e => e.MtoInteresesPorVencer360)
                .HasPrecision(10, 2)
                .HasColumnName("mto_intereses_por_vencer_360");
            entity.Property(e => e.MtoInteresesPorVencerMas360)
                .HasPrecision(10, 2)
                .HasColumnName("mto_intereses_por_vencer_mas_360");
            entity.Property(e => e.MtoOriginal)
                .HasPrecision(10, 2)
                .HasColumnName("mto_original");
            entity.Property(e => e.MtoPorVencer030)
                .HasPrecision(10, 2)
                .HasColumnName("mto_por_vencer_030");
            entity.Property(e => e.MtoPorVencer060)
                .HasPrecision(10, 2)
                .HasColumnName("mto_por_vencer_060");
            entity.Property(e => e.MtoPorVencer090)
                .HasPrecision(10, 2)
                .HasColumnName("mto_por_vencer_090");
            entity.Property(e => e.MtoPorVencer120)
                .HasPrecision(10, 2)
                .HasColumnName("mto_por_vencer_120");
            entity.Property(e => e.MtoPorVencer180)
                .HasPrecision(10, 2)
                .HasColumnName("mto_por_vencer_180");
            entity.Property(e => e.MtoPorVencer360)
                .HasPrecision(10, 2)
                .HasColumnName("mto_por_vencer_360");
            entity.Property(e => e.MtoPorVencerMas360)
                .HasPrecision(10, 2)
                .HasColumnName("mto_por_vencer_mas_360");
            entity.Property(e => e.MtoProrrogado)
                .HasColumnType("int(1)")
                .HasColumnName("mto_prorrogado");
            entity.Property(e => e.MtoSaneado)
                .HasPrecision(10, 2)
                .HasColumnName("mto_saneado");
            entity.Property(e => e.MtoVencido015)
                .HasPrecision(10, 2)
                .HasColumnName("mto_vencido_015");
            entity.Property(e => e.MtoVencido030)
                .HasPrecision(10, 2)
                .HasColumnName("mto_vencido_030");
            entity.Property(e => e.MtoVencido060)
                .HasPrecision(10, 2)
                .HasColumnName("mto_vencido_060");
            entity.Property(e => e.MtoVencido090)
                .HasPrecision(10, 2)
                .HasColumnName("mto_vencido_090");
            entity.Property(e => e.MtoVencido120)
                .HasPrecision(10, 2)
                .HasColumnName("mto_vencido_120");
            entity.Property(e => e.MtoVencido180)
                .HasPrecision(10, 2)
                .HasColumnName("mto_vencido_180");
            entity.Property(e => e.MtoVencido360)
                .HasPrecision(10, 2)
                .HasColumnName("mto_vencido_360");
            entity.Property(e => e.MtoVencidoMas360)
                .HasPrecision(10, 2)
                .HasColumnName("mto_vencido_mas_360");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(0)
                .HasDefaultValueSql("''")
                .IsFixedLength()
                .HasColumnName("observaciones")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.OtrasComisionesPorCobrar)
                .HasColumnType("int(1)")
                .HasColumnName("otras_comisiones_por_cobrar");
            entity.Property(e => e.PlazoProrroga)
                .HasColumnType("int(1)")
                .HasColumnName("plazo_prorroga");
            entity.Property(e => e.Provision)
                .HasColumnType("int(1)")
                .HasColumnName("provision");
            entity.Property(e => e.Saldo)
                .HasPrecision(10, 2)
                .HasComment("Monto principal")
                .HasColumnName("saldo");
            entity.Property(e => e.Tasa)
                .HasColumnType("int(1)")
                .HasColumnName("tasa");
            entity.Property(e => e.TasaContrato)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tasa_contrato");
            entity.Property(e => e.TasaCostoEfectiva)
                .HasColumnType("int(4)")
                .HasColumnName("tasa_costo_efectiva");
            entity.Property(e => e.TipoCambioOficial)
                .HasPrecision(6, 4)
                .HasColumnName("tipo_cambio_oficial");
        });

        modelBuilder.Entity<VwlistaCorte>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwlista_cortes");

            entity.Property(e => e.Activos)
                .HasPrecision(23)
                .HasColumnName("activos");
            entity.Property(e => e.Cancelados)
                .HasPrecision(23)
                .HasColumnName("cancelados");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(45)
                .HasComment("marzo 2020, abril 2020")
                .HasColumnName("descripcion");
            entity.Property(e => e.Desembolsado)
                .HasPrecision(32, 2)
                .HasColumnName("desembolsado");
            entity.Property(e => e.MesCorte)
                .HasMaxLength(20)
                .HasComment("01-2020, 02-2020...")
                .HasColumnName("mes_corte");
            entity.Property(e => e.Pagos)
                .HasPrecision(32, 2)
                .HasColumnName("pagos");
            entity.Property(e => e.SaldoCorte)
                .HasPrecision(32, 2)
                .HasColumnName("saldo_corte");
        });

        modelBuilder.Entity<Vwmicroseguro>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwmicroseguro");

            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Beneficiario)
                .HasMaxLength(91)
                .HasDefaultValueSql("''")
                .HasColumnName("beneficiario")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.CedulaBeneficiario)
                .HasMaxLength(16)
                .HasDefaultValueSql("''")
                .HasColumnName("cedula_beneficiario");
            entity.Property(e => e.Departamento)
                .HasMaxLength(45)
                .HasColumnName("departamento");
            entity.Property(e => e.Direccion)
                .HasMaxLength(244)
                .HasColumnName("direccion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Edad)
                .HasColumnType("double(17,0)")
                .HasColumnName("edad");
            entity.Property(e => e.FechaInicia).HasColumnName("fecha_inicia");
            entity.Property(e => e.FechaNacimiento)
                .HasMaxLength(10)
                .HasColumnName("fecha_nacimiento")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.FechaVence).HasColumnName("fecha_vence");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasColumnName("monto");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(45)
                .HasColumnName("observaciones");
            entity.Property(e => e.Parentesco)
                .HasMaxLength(45)
                .HasComment("MADRE\nHIJO\nHIJA\nSOBRINO")
                .HasColumnName("parentesco");
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .HasDefaultValueSql("''")
                .HasColumnName("sexo")
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");
            entity.Property(e => e.Telefono)
                .HasMaxLength(45)
                .HasColumnName("telefono")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Tipo)
                .HasMaxLength(45)
                .HasComment("TITULAR\nHIJO\nHIJA\nCONYUGE")
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<Vwpago>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwpagos");

            entity.Property(e => e.Accion)
                .HasDefaultValueSql("'N'")
                .HasComment("A  anular\nR restaurar\nN nada\nPara usar en los triggers")
                .HasColumnType("enum('A','R','N')")
                .HasColumnName("accion")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.ActSaldo)
                .HasDefaultValueSql("'0'")
                .HasComment("0 no actualizar en el trigger el saldo de la cuota\n1 actualizar en el trigger el saldo de la cuota")
                .HasColumnName("act_saldo");
            entity.Property(e => e.Anulado)
                .HasDefaultValueSql("'NO'")
                .HasColumnType("enum('NO','SI')")
                .HasColumnName("anulado")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(45)
                .HasColumnName("apellidos")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Codpago)
                .HasColumnType("int(11)")
                .HasColumnName("codpago");
            entity.Property(e => e.CuotaNo)
                .HasColumnType("int(11)")
                .HasColumnName("cuota_no");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Idpago)
                .HasColumnName("idpago")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Intereses)
                .HasPrecision(10, 2)
                .HasColumnName("intereses");
            entity.Property(e => e.Mora)
                .HasPrecision(32, 2)
                .HasColumnName("mora");
            entity.Property(e => e.MoraActual)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("La mora que se calculo antes de realizar el pago y que sirve para revertir el mismo")
                .HasColumnName("mora_actual");
            entity.Property(e => e.MoraPend)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasComment("Guarda la mora que habia pendiente o saldo antes de aplicar el pago")
                .HasColumnName("mora_pend");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Nombres)
                .HasMaxLength(45)
                .HasColumnName("nombres")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Numcuota)
                .HasColumnType("int(11)")
                .HasColumnName("numcuota");
            entity.Property(e => e.Numdesembolso)
                .HasColumnType("int(11)")
                .HasColumnName("numdesembolso");
            entity.Property(e => e.Pp)
                .HasPrecision(10, 2)
                .HasColumnName("pp");
            entity.Property(e => e.Recaudador)
                .HasMaxLength(45)
                .HasDefaultValueSql("'admin'")
                .HasComment("Persona que realizo el cobro")
                .HasColumnName("recaudador")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(45)
                .HasColumnName("sucursal")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
        });

        modelBuilder.Entity<VwsaldosCartera>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwsaldos_cartera");

            entity.Property(e => e.Cedula)
                .HasMaxLength(16)
                .HasColumnName("cedula")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.Codcliente)
                .HasColumnType("int(11)")
                .HasColumnName("codcliente");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("monto");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("nombrecompleto")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
            entity.Property(e => e.SaldoTotal)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("saldo_total");
            entity.Property(e => e.SucursalAlta)
                .HasMaxLength(45)
                .HasColumnName("sucursal_alta")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
        });

        modelBuilder.Entity<Vwtienepago>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwtienepagos");

            entity.Property(e => e.Cant)
                .HasColumnType("bigint(21)")
                .HasColumnName("cant");
            entity.Property(e => e.DesembolsoId)
                .HasColumnName("desembolso_id")
                .UseCollation("utf8_general_ci")
                .HasCharSet("utf8");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
