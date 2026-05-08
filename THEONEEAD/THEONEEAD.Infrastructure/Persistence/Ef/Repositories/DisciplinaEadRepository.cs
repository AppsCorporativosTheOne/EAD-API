using Microsoft.EntityFrameworkCore;
using THEONEEAD.Application.Contracts.Repositories;
using THEONEEAD.Domain.Entities;

namespace THEONEEAD.Infrastructure.Persistence.Ef.Repositories;

public sealed class DisciplinaEadRepository : IDisciplinaEadRepository
{
    private readonly AcademicMySqlDbContext _db;

    public DisciplinaEadRepository(AcademicMySqlDbContext db)
    {
        _db = db;
    }

    public Task AdicionarAsync(DisciplinaEad disciplina, CancellationToken cancellationToken = default)
    {
        _db.DisciplinasEad.Add(disciplina);
        return Task.CompletedTask;
    }

    public async Task<DisciplinaEad?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.DisciplinasEad.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<DisciplinaEad>> ListarPorCursoEadIdAsync(int cursoEadId, CancellationToken cancellationToken = default)
    {
        return await _db.DisciplinasEad.AsNoTracking()
            .Where(x => x.CursoEadId == cursoEadId)
            .OrderBy(x => x.Ordem)
            .ToListAsync(cancellationToken);
    }
}
