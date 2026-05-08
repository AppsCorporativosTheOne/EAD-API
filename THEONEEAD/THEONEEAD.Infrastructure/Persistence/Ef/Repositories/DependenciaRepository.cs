using Microsoft.EntityFrameworkCore;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Entities;
using THEONEEAD.Domain.Enums;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Repositories;

public sealed class DependenciaRepository : IDependenciaRepository
{
    private readonly AcademicMySqlDbContext _db;

    public DependenciaRepository(AcademicMySqlDbContext db)
    {
        _db = db;
    }

    public Task AdicionarAsync(Dependencia dependencia, CancellationToken cancellationToken = default)
    {
        _db.DependenciasEad.Add(dependencia);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<Dependencia>> ListarPorCursoEadAsync(int cursoEadId, CancellationToken cancellationToken = default)
    {
        var disciplinaIds = await _db.DisciplinasEad.AsNoTracking()
            .Where(d => d.CursoEadId == cursoEadId)
            .Select(d => d.Id)
            .ToListAsync(cancellationToken);
        var disciplinaSet = disciplinaIds.ToHashSet();

        var conteudoIds = await _db.ConteudosEad.AsNoTracking()
            .Where(c => disciplinaSet.Contains(c.DisciplinaEadId))
            .Select(c => c.Id)
            .ToListAsync(cancellationToken);
        var conteudoSet = conteudoIds.ToHashSet();

        var depDisc = await _db.DependenciasEad.AsNoTracking()
            .Where(d => d.Tipo == TipoDependencia.Disciplina
                        && disciplinaSet.Contains(d.OrigemId)
                        && disciplinaSet.Contains(d.DestinoId))
            .ToListAsync(cancellationToken);

        var depCont = await _db.DependenciasEad.AsNoTracking()
            .Where(d => d.Tipo == TipoDependencia.Conteudo
                        && conteudoSet.Contains(d.OrigemId)
                        && conteudoSet.Contains(d.DestinoId))
            .ToListAsync(cancellationToken);

        return depDisc.Concat(depCont).ToList();
    }
}
