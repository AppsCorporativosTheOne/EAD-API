using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Entities;

[Table("ead_cobranca_parcelas")]
public sealed class EadCobrancaParcelaEntity
{
    public long Id { get; set; }
    public int EstudanteId { get; set; }
    public int CursoAcademicoId { get; set; }
    public Guid GrupoId { get; set; }
    /// <summary>0 = única, 1 = recorrente (parcela de série).</summary>
    public byte TipoCobranca { get; set; }
    public int IndiceParcela { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public long? ValorCentavos { get; set; }
    public DateTime DataVencimentoUtc { get; set; }
    public bool AdministradorMarcouPago { get; set; }
    public DateTime? DataPagoUtc { get; set; }
    public string? CalendarioEventoId { get; set; }
    public DateTime CriadoEmUtc { get; set; }
    public DateTime? AtualizadoEmUtc { get; set; }
}

public sealed class EadCobrancaParcelaConfiguration : IEntityTypeConfiguration<EadCobrancaParcelaEntity>
{
    public void Configure(EntityTypeBuilder<EadCobrancaParcelaEntity> b)
    {
        b.ToTable("ead_cobranca_parcelas");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedOnAdd();
        b.Property(x => x.EstudanteId).HasColumnName("estudante_id").IsRequired();
        b.Property(x => x.CursoAcademicoId).HasColumnName("curso_academico_id").IsRequired();
        b.Property(x => x.GrupoId).HasColumnName("grupo_id").IsRequired();
        b.Property(x => x.TipoCobranca).HasColumnName("tipo_cobranca").IsRequired();
        b.Property(x => x.IndiceParcela).HasColumnName("indice_parcela").IsRequired();
        b.Property(x => x.Titulo).HasColumnName("titulo").HasMaxLength(200).IsRequired();
        b.Property(x => x.ValorCentavos).HasColumnName("valor_centavos");
        b.Property(x => x.DataVencimentoUtc).HasColumnName("data_vencimento_utc").HasColumnType("date").IsRequired();
        b.Property(x => x.AdministradorMarcouPago).HasColumnName("administrador_marcou_pago").IsRequired();
        b.Property(x => x.DataPagoUtc).HasColumnName("data_pago_utc");
        b.Property(x => x.CalendarioEventoId).HasColumnName("calendario_evento_id").HasMaxLength(32);
        b.Property(x => x.CriadoEmUtc).HasColumnName("criado_em_utc").IsRequired();
        b.Property(x => x.AtualizadoEmUtc).HasColumnName("atualizado_em_utc");
        b.HasIndex(x => x.EstudanteId);
        b.HasIndex(x => x.CursoAcademicoId);
        b.HasIndex(x => x.DataVencimentoUtc);
        b.HasIndex(x => x.GrupoId);
    }
}
