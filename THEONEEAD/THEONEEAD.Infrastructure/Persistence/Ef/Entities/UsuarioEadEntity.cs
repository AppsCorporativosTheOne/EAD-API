using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Entities;

/// <summary>Tabela MySQL existente <c>usuarios_ead</c> (dump Seminário).</summary>
public sealed class UsuarioEadEntity
{
    public int Id { get; set; }
    public bool Status { get; set; }
    public string Login { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public byte Perfil { get; set; }
    public string? RecuperaSenhaToken { get; set; }
    /// <summary>JWT de validação de e-mail para primeiro acesso (coluna <c>primeiro_acesso</c>).</summary>
    public string? TokenPrimeiroAcessoEmail { get; set; }

    /// <summary>Linke ao aluno na base acadêmica (script ALTER — opcional até rodar migração).</summary>
    public int? EstudanteIdAcademico { get; set; }

    public DateTime? UltimoAcessoUtc { get; set; }
}

public sealed class UsuarioEadConfiguration : IEntityTypeConfiguration<UsuarioEadEntity>
{
    public void Configure(EntityTypeBuilder<UsuarioEadEntity> b)
    {
        b.ToTable("usuarios_ead");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedOnAdd();
        b.Property(x => x.Status).HasColumnName("status").IsRequired();
        b.Property(x => x.Login).HasColumnName("login").HasMaxLength(150).IsRequired();
        b.HasIndex(x => x.Login).IsUnique();
        b.Property(x => x.Senha).HasColumnName("senha").HasMaxLength(1000).IsRequired();
        b.Property(x => x.Perfil).HasColumnName("perfil").HasColumnType("tinyint").IsRequired();

        // Colunas já existentes no dump
        b.Property(x => x.RecuperaSenhaToken).HasColumnName("recupera_senha").HasMaxLength(1000).IsRequired(false);
        b.Property(x => x.TokenPrimeiroAcessoEmail).HasColumnName("primeiro_acesso").HasMaxLength(1000).IsRequired(false);

        // Opcionais: executar Scripts/alter_usuarios_ead_extrafields.sql quando for usar vínculo explícito
        b.Property(x => x.EstudanteIdAcademico).HasColumnName("estudante_id").IsRequired(false);
        b.Property(x => x.UltimoAcessoUtc).HasColumnName("ultimo_acesso").IsRequired(false);
    }
}
