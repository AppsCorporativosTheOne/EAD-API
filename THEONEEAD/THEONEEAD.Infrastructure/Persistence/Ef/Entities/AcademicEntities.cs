using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Entities;

[Table("cursos")]
public sealed class CursoAcademicoEntity
{
    public int Id { get; set; }
    public string Curso { get; set; } = string.Empty;
    /// <summary>No dump MySQL esta coluna é NULLABLE (<c>cursos.instituicao_id DEFAULT NULL</c>).</summary>
    public int? InstituicaoId { get; set; }
    public int TipoCurso { get; set; }
}

public sealed class CursoAcademicoConfiguration : IEntityTypeConfiguration<CursoAcademicoEntity>
{
    public void Configure(EntityTypeBuilder<CursoAcademicoEntity> b)
    {
        b.ToTable("cursos");
        b.HasKey(x => x.Id);
        b.Property(x => x.Curso).HasMaxLength(255);
        b.Property(x => x.InstituicaoId).HasColumnName("instituicao_id").IsRequired(false);
        b.Property(x => x.TipoCurso).HasColumnName("tipo_curso").IsRequired();
    }
}

[Table("estudantes_cursos")]
public sealed class EstudanteCursoEntity
{
    public int Id { get; set; }
    /// <summary>No dump: <c>estudantes_cursos.estudante_id int DEFAULT NULL</c>.</summary>
    public int? EstudanteId { get; set; }
    /// <summary>No dump: <c>estudantes_cursos.curso_id int DEFAULT NULL</c>.</summary>
    public int? CursoId { get; set; }
    public int TurmaId { get; set; }
    public int InstituicaoId { get; set; }

    /// <summary>Valores no dump: <c>enum('Ativo','Concluído','Trancado','Desistente')</c>.</summary>
    public string StatusCurso { get; set; } = string.Empty;
}

public sealed class EstudanteCursoConfiguration : IEntityTypeConfiguration<EstudanteCursoEntity>
{
    public void Configure(EntityTypeBuilder<EstudanteCursoEntity> b)
    {
        b.ToTable("estudantes_cursos");
        b.HasKey(x => x.Id);
        b.Property(x => x.EstudanteId).HasColumnName("estudante_id").IsRequired(false);
        b.Property(x => x.CursoId).HasColumnName("curso_id").IsRequired(false);
        b.Property(x => x.TurmaId).HasColumnName("turma_id");
        b.Property(x => x.InstituicaoId).HasColumnName("instituicao_id");
        b.Property(x => x.StatusCurso).HasColumnName("status_curso").HasMaxLength(32).IsRequired();
        b.HasIndex(x => new { x.EstudanteId, x.CursoId });
    }
}
