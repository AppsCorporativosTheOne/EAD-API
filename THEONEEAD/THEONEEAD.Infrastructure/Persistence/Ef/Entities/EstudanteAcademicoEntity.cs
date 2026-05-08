using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Entities;

/// <summary>Leitura mínima de <c>estudantes</c> para CPF/e-mail nos fluxos de auth.</summary>
public sealed class EstudanteAcademicoEntity
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
}

public sealed class EstudanteAcademicoConfiguration : IEntityTypeConfiguration<EstudanteAcademicoEntity>
{
    public void Configure(EntityTypeBuilder<EstudanteAcademicoEntity> b)
    {
        b.ToTable("estudantes");
        b.HasKey(x => x.Id);
        b.Property(x => x.Email).HasMaxLength(100);
        b.Property(x => x.Cpf).HasMaxLength(14).IsRequired();
    }
}
