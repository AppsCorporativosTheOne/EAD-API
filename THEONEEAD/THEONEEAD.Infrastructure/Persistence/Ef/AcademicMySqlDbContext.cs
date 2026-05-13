using Microsoft.EntityFrameworkCore;
using THEONEEAD.Domain.Entities;
using THEONEEAD.Infrastructure.Persistence.Ef.Configurations;
using THEONEEAD.Infrastructure.Persistence.Ef.Entities;

namespace THEONEEAD.Infrastructure.Persistence.Ef;

public sealed class AcademicMySqlDbContext : DbContext
{
    public AcademicMySqlDbContext(DbContextOptions<AcademicMySqlDbContext> options) : base(options)
    {
    }

    public DbSet<CursoAcademicoEntity> CursosAcademicos => Set<CursoAcademicoEntity>();
    public DbSet<EstudanteCursoEntity> EstudantesCursos => Set<EstudanteCursoEntity>();
    public DbSet<EstudanteAcademicoEntity> Estudantes => Set<EstudanteAcademicoEntity>();
    public DbSet<UsuarioEadEntity> UsuariosEad => Set<UsuarioEadEntity>();

    public DbSet<CursoEad> CursoEad => Set<CursoEad>();
    public DbSet<DisciplinaEad> DisciplinasEad => Set<DisciplinaEad>();
    public DbSet<Conteudo> ConteudosEad => Set<Conteudo>();
    public DbSet<Dependencia> DependenciasEad => Set<Dependencia>();
    public DbSet<EadCobrancaParcelaEntity> EadCobrancaParcelas => Set<EadCobrancaParcelaEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CursoAcademicoConfiguration());
        modelBuilder.ApplyConfiguration(new EstudanteCursoConfiguration());
        modelBuilder.ApplyConfiguration(new EstudanteAcademicoConfiguration());
        modelBuilder.ApplyConfiguration(new UsuarioEadConfiguration());
        modelBuilder.ApplyConfiguration(new CursoEadConfiguration());
        modelBuilder.ApplyConfiguration(new DisciplinaEadConfiguration());
        modelBuilder.ApplyConfiguration(new ConteudoConfiguration());
        modelBuilder.ApplyConfiguration(new DependenciaConfiguration());
        modelBuilder.ApplyConfiguration(new EadCobrancaParcelaConfiguration());
    }
}
