using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Configurations;

public sealed class CursoEadConfiguration : IEntityTypeConfiguration<CursoEad>
{
    public void Configure(EntityTypeBuilder<CursoEad> b)
    {
        b.ToTable("curso_ead");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedOnAdd();
        b.Property(x => x.CursoId).HasColumnName("curso_id").IsRequired();
        b.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(500).IsRequired();
        b.Property(x => x.Sequencial).HasColumnName("sequencial").IsRequired();
        b.HasIndex(x => x.CursoId).IsUnique();
    }
}

public sealed class DisciplinaEadConfiguration : IEntityTypeConfiguration<DisciplinaEad>
{
    public void Configure(EntityTypeBuilder<DisciplinaEad> b)
    {
        b.ToTable("disciplinas_ead");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedOnAdd();
        b.Property(x => x.CursoEadId).HasColumnName("curso_ead_id").IsRequired();
        b.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(500).IsRequired();
        b.Property(x => x.Ordem).HasColumnName("ordem").IsRequired();
        b.HasIndex(x => new { x.CursoEadId, x.Ordem });
    }
}

public sealed class ConteudoConfiguration : IEntityTypeConfiguration<Conteudo>
{
    public void Configure(EntityTypeBuilder<Conteudo> b)
    {
        b.ToTable("conteudos_ead");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedOnAdd();
        b.Property(x => x.DisciplinaEadId).HasColumnName("disciplina_ead_id").IsRequired();
        b.Property(x => x.Titulo).HasColumnName("titulo").HasMaxLength(500).IsRequired();
        b.Property(x => x.Tipo).HasColumnName("tipo").HasConversion<int>().IsRequired();
        b.Property(x => x.UrlVideo).HasColumnName("url_video").HasMaxLength(2000);
        b.Property(x => x.UrlSlides).HasColumnName("url_slides").HasMaxLength(2000);
        b.Property(x => x.ConteudoTexto).HasColumnName("conteudo_texto");
        b.Property(x => x.Ordem).HasColumnName("ordem").IsRequired();
        b.Property(x => x.DuracaoSegundos).HasColumnName("duracao_segundos").IsRequired(false);
        b.HasIndex(x => new { x.DisciplinaEadId, x.Ordem });
    }
}

public sealed class DependenciaConfiguration : IEntityTypeConfiguration<Dependencia>
{
    public void Configure(EntityTypeBuilder<Dependencia> b)
    {
        b.ToTable("dependencias_ead");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedOnAdd();
        b.Property(x => x.OrigemId).HasColumnName("origem_id").IsRequired();
        b.Property(x => x.DestinoId).HasColumnName("destino_id").IsRequired();
        b.Property(x => x.Tipo).HasColumnName("tipo").HasConversion<int>().IsRequired();
        b.HasIndex(x => new { x.Tipo, x.DestinoId });
    }
}
